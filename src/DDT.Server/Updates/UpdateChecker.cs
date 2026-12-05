// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts.Server;
using DDT.Server.Live;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;

namespace DDT.Server.Updates;

// Asks the release feed for a newer release once a day, and when an administrator asks. Nothing is downloaded.
public sealed partial class UpdateChecker(
    IReleaseFeed feed,
    UpdateState state,
    UpdateViews views,
    LiveNotifier live,
    TimeProvider timeProvider,
    ILogger<UpdateChecker> logger) : BackgroundService
{
    // Leaves the start to the services that matter to machines.
    public static readonly TimeSpan FirstCheck = TimeSpan.FromMinutes(2);

    public static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    // GitHub allows 60 requests an hour per address without a token, and other software behind the same NAT counts too.
    public static readonly TimeSpan MinimumGap = TimeSpan.FromMinutes(1);

    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly Lock _pushLock = new();
    private DateTimeOffset? _lastAskedUtc;
    private (bool Check, bool PreReleases)? _pushedOptions;

    // Within a minute of the last request, returns what is known.
    public async Task<UpdateView> CheckNowAsync(CancellationToken cancellationToken)
    {
        await CheckAsync(cancellationToken).ConfigureAwait(false);

        return views.Describe();
    }

    public override void Dispose()
    {
        _gate.Dispose();
        base.Dispose();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using IDisposable watch = ChangeToken.OnChange(views.GetSettingsChangeToken, SettingsChanged);

        try
        {
            await Task.Delay(FirstCheck, timeProvider, stoppingToken).ConfigureAwait(false);

            while (true)
            {
                if (views.Refusal is null)
                {
                    await CheckAsync(stoppingToken).ConfigureAwait(false);
                }

                await Task.Delay(Interval, timeProvider, stoppingToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }

    private async Task CheckAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            DateTimeOffset now = timeProvider.GetUtcNow();

            if (now - _lastAskedUtc < MinimumGap)
            {
                return;
            }

            _lastAskedUtc = now;
            UpdateOptions options = views.Options;
            ReleaseFeedAnswer answer = await feed.NewestAsync(options.PreReleases, cancellationToken).ConfigureAwait(false);
            Log(answer, options);

            bool changed = state.Change(status => answer.Failure is null
                ? new UpdateStatus(now, null, answer.Release)
                : status with { LastCheckedUtc = now, Problem = answer.Problem });

            if (changed)
            {
                Push();
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    // Turning pre-releases off drops one that was remembered. The panel learns of the new options with the view.
    private void SettingsChanged()
    {
        UpdateOptions options = views.Options;
        bool changed = state.Change(status => !options.PreReleases && status.Newest is { PreRelease: true } ? status with { Newest = null } : status);

        lock (_pushLock)
        {
            changed |= _pushedOptions != (options.Check, options.PreReleases);
        }

        if (changed)
        {
            Push();
        }
    }

    private void Push()
    {
        UpdateView view = views.Describe();

        lock (_pushLock)
        {
            _pushedOptions = (view.CheckEnabled, view.PreReleases);
        }

        live.UpdateChanged(view);
    }

    private void Log(ReleaseFeedAnswer answer, UpdateOptions options)
    {
        if (answer.Problem is { } problem)
        {
            LogFailed(problem.Text);
        }
        else if (views.IsAvailable(answer.Release, options))
        {
            LogAvailable(answer.Release!.Version.ToString(), views.RunningVersion);
        }
        else
        {
            LogNoneNewer(views.RunningVersion);
        }
    }

    [LoggerMessage(EventId = 110, Level = LogLevel.Information, Message = "Checked for updates: {Version} is out, this server runs {Running}")]
    private partial void LogAvailable(string version, string running);

    [LoggerMessage(EventId = 111, Level = LogLevel.Information, Message = "Checked for updates: none newer than {Running}")]
    private partial void LogNoneNewer(string running);

    // Not a warning: a server without internet access is a normal install.
    [LoggerMessage(EventId = 112, Level = LogLevel.Information, Message = "Could not check for updates: {Reason}")]
    private partial void LogFailed(string reason);
}
