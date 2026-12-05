// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts.Accounts;
using DDT.Contracts.Applications;
using DDT.Contracts.Audit;
using DDT.Contracts.BootImage;
using DDT.Contracts.Deployments;
using DDT.Contracts.Images;
using DDT.Contracts.Import;
using DDT.Contracts.Machines;
using DDT.Contracts.Packages;
using DDT.Contracts.Rules;
using DDT.Contracts.Sequences;
using DDT.Contracts.Server;
using DDT.Contracts.Settings;
using DDT.Contracts.Tokens;
using DDT.Contracts.Users;
using DDT.Server.Deployments;
using DDT.Server.LinuxBoot;
using DDT.Server.Machines;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using DeploymentStep = DDT.Server.Deployments.DeploymentStep;

namespace DDT.Server.Live;

// The request that causes a push doesn't await it. Otherwise a browser that stops reading could hold up an agent's
// poll or an operator's approval.
public sealed partial class LiveNotifier(
    IHubContext<LiveHub> hub,
    TimeProvider timeProvider,
    IHostApplicationLifetime lifetime,
    ILogger<LiveNotifier> logger,
    BootChoices? bootChoices = null)
{
    // A running sequence reports every few seconds, and every browser redraws the machine's row for each push.
    public static readonly TimeSpan MachinePushInterval = TimeSpan.FromSeconds(1);

    // An agent flushes its log every few seconds, and a watcher reads what is new with each push.
    public static readonly TimeSpan LogPushInterval = TimeSpan.FromSeconds(1);

    private const int RememberedRuns = 1024;

    private const int RememberedRemovals = 256;

    private readonly PushThrottle _machines = new(timeProvider, MachinePushInterval, lifetime.ApplicationStopping);

    private readonly PushThrottle _logs = new(timeProvider, LogPushInterval, lifetime.ApplicationStopping);

    // Keyed by run, not by machine, so a new run never waits behind the push for the machine's previous run.
    private readonly PushThrottle _runs = new(timeProvider, MachinePushInterval, lifetime.ApplicationStopping);

    private readonly Lock _runLock = new();

    // The last push sent for each run. Most machine pushes come from polls that don't change the run, and those send no
    // run push. It's cleared once it holds RememberedRuns entries. At worst, that sends a run again.
    private readonly Dictionary<Guid, RunHistoryItem> _runsSent = [];

    // Removed machines. Their runs were deleted with them, so a run push that's still waiting isn't sent. A machine
    // that comes back registers under a new ID, so remembering the last few hundred is enough.
    private readonly Queue<Guid> _removedOrder = [];
    private readonly HashSet<Guid> _removed = [];

    // Deployment is the one the Machines page shows for this machine (see MachineSummaries.From). The summary is built
    // now, so a push the throttle delays still carries the latest state. The run history gets the deployment as a row.
    public void MachineChanged(Machine machine, Deployment? deployment)
    {
        ArgumentNullException.ThrowIfNull(machine);

        MachineSummary summary = MachineSummaries.From(machine, deployment);
        _machines.Push(summary.Id, () => PushAsync(summary));

        // What the machine starts from the network next may have changed with it.
        bootChoices?.Changed(machine);

        if (deployment is not null)
        {
            RunHistoryItem run = RunHistoryItems.From(machine, deployment);
            _runs.Push(deployment.Id, () => PushRunAsync(run));
        }
    }

    // Only the connections that watch the machine get its steps.
    public void RunStepsChanged(Guid machineId, IEnumerable<DeploymentStep> steps)
    {
        ArgumentNullException.ThrowIfNull(steps);

        foreach (DeploymentStep step in steps)
        {
            _ = PushToWatchersAsync(
                machineId,
                LiveEvents.RunStepChanged,
                new RunStepChangedEvent(machineId, step.DeploymentId, DeploymentSummaries.Step(step)));
        }
    }

    // The variables a run's steps set, only to the connections that watch the machine.
    public void RunVariablesChanged(Guid machineId, Guid deploymentId, IReadOnlyDictionary<string, string> variables)
    {
        ArgumentNullException.ThrowIfNull(variables);

        _ = PushToWatchersAsync(machineId, LiveEvents.RunVariablesChanged, new RunVariablesChangedEvent(machineId, deploymentId, variables));
    }

    public void MachineLogAppended(Guid machineId, long lastLineId) =>
        _logs.Push(
            machineId,
            () => PushToWatchersAsync(machineId, LiveEvents.MachineLogAppended, new MachineLogAppendedEvent(machineId, lastLineId)));

    // A push that still waits would bring a removed machine back to the page.
    public void MachinesRemoved(IEnumerable<Guid> machineIds)
    {
        ArgumentNullException.ThrowIfNull(machineIds);

        Guid[] removed = [.. machineIds];
        bootChoices?.Removed(removed);

        foreach (Guid machineId in removed)
        {
            _machines.Discard(machineId);
        }

        lock (_runLock)
        {
            foreach (Guid machineId in removed.Where(_removed.Add))
            {
                _removedOrder.Enqueue(machineId);
            }

            while (_removedOrder.Count > RememberedRemovals)
            {
                _removed.Remove(_removedOrder.Dequeue());
            }
        }

        _ = PushEventAsync(LiveEvents.MachinesRemoved, new MachinesRemovedEvent(removed));
    }

    public void ImageChanged(ImageSummary image)
    {
        ArgumentNullException.ThrowIfNull(image);

        _ = PushEventAsync(LiveEvents.ImageChanged, image);
    }

    public void ImagesRemoved(IEnumerable<Guid> imageIds)
    {
        ArgumentNullException.ThrowIfNull(imageIds);

        _ = PushEventAsync(LiveEvents.ImagesRemoved, new ImagesRemovedEvent([.. imageIds]));
    }

    public void PackageChanged(PackageSummary package)
    {
        ArgumentNullException.ThrowIfNull(package);

        _ = PushEventAsync(LiveEvents.PackageChanged, package);
    }

    public void PackagesRemoved(IEnumerable<Guid> packageIds)
    {
        ArgumentNullException.ThrowIfNull(packageIds);

        _ = PushEventAsync(LiveEvents.PackagesRemoved, new PackagesRemovedEvent([.. packageIds]));
    }

    public void RulesChanged(RuleView[] rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        _ = PushEventAsync(LiveEvents.RulesChanged, rules);
    }

    public void RolesChanged(MachineRoleView[] roles)
    {
        ArgumentNullException.ThrowIfNull(roles);

        _ = PushEventAsync(LiveEvents.RolesChanged, roles);
    }

    public void BootImageChanged(BootImageView bootImage)
    {
        ArgumentNullException.ThrowIfNull(bootImage);

        _ = PushEventAsync(LiveEvents.BootImageChanged, bootImage);
    }

    public void BootImageJobOutput(BootImageJobOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        _ = PushEventAsync(LiveEvents.BootImageJobOutput, output);
    }

    // Audit rows are for administrators only.
    public void AuditAppended(AuditEntry[] entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        _ = PushToAdministratorsAsync(LiveEvents.AuditAppended, entries);
    }

    public void TokenChanged(ApiTokenView token)
    {
        ArgumentNullException.ThrowIfNull(token);

        _ = PushToGroupsAsync([LiveGroups.Administrators, LiveGroups.User(token.UserId)], LiveEvents.TokenChanged, token);
    }

    public void SequenceChanged(SequenceChangedEvent change)
    {
        ArgumentNullException.ThrowIfNull(change);

        _ = PushEventAsync(LiveEvents.SequenceChanged, change);
    }

    public void UserChanged(UserView user)
    {
        ArgumentNullException.ThrowIfNull(user);

        _ = PushToAdministratorsAsync(LiveEvents.UserChanged, user);
    }

    public void UsersRemoved(IEnumerable<Guid> userIds)
    {
        ArgumentNullException.ThrowIfNull(userIds);

        _ = PushToAdministratorsAsync(LiveEvents.UsersRemoved, new UsersRemovedEvent([.. userIds]));
    }

    // View is the section's SettingsSectionView. It holds no secret, only whether each is set.
    public void SettingsChanged(object view, bool operatorsMayRead)
    {
        ArgumentNullException.ThrowIfNull(view);

        _ = PushToGroupsAsync(
            operatorsMayRead ? [LiveGroups.Administrators, LiveGroups.Operators] : [LiveGroups.Administrators],
            LiveEvents.SettingsChanged,
            view);
    }

    public void PxeInterfacesChanged(IReadOnlyList<PxeHostInterfaces> hosts)
    {
        ArgumentNullException.ThrowIfNull(hosts);

        _ = PushToAdministratorsAsync(LiveEvents.PxeInterfacesChanged, hosts);
    }

    public void ImportChanged(ImportStatus status)
    {
        ArgumentNullException.ThrowIfNull(status);

        _ = PushToAdministratorsAsync(LiveEvents.ImportChanged, status);
    }

    public void AgentChanged(AgentBinaryView agent)
    {
        ArgumentNullException.ThrowIfNull(agent);

        _ = PushToAdministratorsAsync(LiveEvents.AgentChanged, agent);
    }

    public void LinuxAgentChanged(AgentBinaryView agent)
    {
        ArgumentNullException.ThrowIfNull(agent);

        _ = PushToAdministratorsAsync(LiveEvents.LinuxAgentChanged, agent);
    }

    public void ConsoleChanged(AgentBinaryView console)
    {
        ArgumentNullException.ThrowIfNull(console);

        _ = PushToAdministratorsAsync(LiveEvents.ConsoleChanged, console);
    }

    public void LinuxConsoleChanged(AgentBinaryView console)
    {
        ArgumentNullException.ThrowIfNull(console);

        _ = PushToAdministratorsAsync(LiveEvents.LinuxConsoleChanged, console);
    }

    public void ConsoleLogoChanged(ConsoleLogoView logo)
    {
        ArgumentNullException.ThrowIfNull(logo);

        _ = PushToGroupsAsync([LiveGroups.Administrators, LiveGroups.Operators], LiveEvents.ConsoleLogoChanged, logo);
    }

    public void CertificateChanged(object view)
    {
        ArgumentNullException.ThrowIfNull(view);

        _ = PushToAdministratorsAsync(LiveEvents.CertificateChanged, view);
    }

    public void UpdateChanged(UpdateView update)
    {
        ArgumentNullException.ThrowIfNull(update);

        _ = PushToAdministratorsAsync(LiveEvents.UpdateChanged, update);
    }

    // Everyone who may read the Accounts page gets it. The view holds no password, only whether one is set.
    public void AccountChanged(AccountView account)
    {
        ArgumentNullException.ThrowIfNull(account);

        _ = PushEventAsync(LiveEvents.AccountChanged, account);
    }

    public void AccountsRemoved(IEnumerable<Guid> accountIds)
    {
        ArgumentNullException.ThrowIfNull(accountIds);

        _ = PushEventAsync(LiveEvents.AccountsRemoved, new AccountsRemovedEvent([.. accountIds]));
    }

    public void ApplicationChanged(ApplicationView application)
    {
        ArgumentNullException.ThrowIfNull(application);

        _ = PushEventAsync(LiveEvents.ApplicationChanged, application);
    }

    public void ApplicationsRemoved(IEnumerable<Guid> applicationIds)
    {
        ArgumentNullException.ThrowIfNull(applicationIds);

        _ = PushEventAsync(LiveEvents.ApplicationsRemoved, new ApplicationsRemovedEvent([.. applicationIds]));
    }

    public void ApplicationBundleChanged(ApplicationBundleView bundle)
    {
        ArgumentNullException.ThrowIfNull(bundle);

        _ = PushEventAsync(LiveEvents.ApplicationBundleChanged, bundle);
    }

    public void ApplicationBundlesRemoved(IEnumerable<Guid> bundleIds)
    {
        ArgumentNullException.ThrowIfNull(bundleIds);

        _ = PushEventAsync(LiveEvents.ApplicationBundlesRemoved, new ApplicationBundlesRemovedEvent([.. bundleIds]));
    }

    // Every event carries what changed, so a page patches what it shows rather than loading it again.
    private async Task PushEventAsync(string liveEvent, object payload)
    {
        try
        {
            await hub.Clients.All.SendAsync(liveEvent, payload, CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            LogEventPushFailed(liveEvent, exception);
        }
    }

    private async Task PushToWatchersAsync(Guid machineId, string liveEvent, object payload)
    {
        try
        {
            await hub.Clients.Group(LiveGroups.Machine(machineId)).SendAsync(liveEvent, payload, CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            LogEventPushFailed(liveEvent, exception);
        }
    }

    private Task PushToAdministratorsAsync(string liveEvent, object payload) => PushToGroupsAsync([LiveGroups.Administrators], liveEvent, payload);

    private async Task PushToGroupsAsync(IReadOnlyList<string> groups, string liveEvent, object payload)
    {
        try
        {
            await hub.Clients.Groups(groups).SendAsync(liveEvent, payload, CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            LogEventPushFailed(liveEvent, exception);
        }
    }

    private async Task PushAsync(MachineSummary summary)
    {
        try
        {
            await hub.Clients.All.SendAsync(LiveEvents.MachineChanged, summary, CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            LogPushFailed(summary.Id, exception);
        }
    }

    private async Task PushRunAsync(RunHistoryItem run)
    {
        lock (_runLock)
        {
            if (_removed.Contains(run.MachineId) || (_runsSent.TryGetValue(run.Run.Id, out RunHistoryItem? sent) && sent == run))
            {
                return;
            }

            if (_runsSent.Count >= RememberedRuns)
            {
                _runsSent.Clear();
            }

            _runsSent[run.Run.Id] = run;
        }

        await PushEventAsync(LiveEvents.RunChanged, run).ConfigureAwait(false);
    }

    [LoggerMessage(EventId = 430, Level = LogLevel.Warning, Message = "Could not push the change to machine {MachineId}")]
    private partial void LogPushFailed(Guid machineId, Exception exception);

    [LoggerMessage(EventId = 431, Level = LogLevel.Warning, Message = "Could not push the event {LiveEvent}")]
    private partial void LogEventPushFailed(string liveEvent, Exception exception);
}
