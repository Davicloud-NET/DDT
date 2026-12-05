// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts.Messages;
using DDT.Contracts.Server;
using DDT.Core;
using DDT.Server.Data;
using DDT.Server.Settings;
using Microsoft.Extensions.Primitives;

namespace DDT.Server.Updates;

// What the server knows about updates, as the panel shows it, from the last check, the settings and the install.
public sealed class UpdateViews(UpdateState state, DdtSettings settings, InstallKind kind, DatabaseStart start)
{
    public InstallKind Kind => kind;

    public UpdateOptions Options => settings.Current.Updates;

    // Null while the server may ask GitHub.
    public ServerMessage? Refusal =>
        kind == InstallKind.Source ? ServerMessages.UpdatesFromSource.With()
        : !Options.Check ? ServerMessages.UpdatesCheckOff.With()
        : null;

    public string RunningVersion => start.Version;

    public IChangeToken GetSettingsChangeToken() => settings.GetChangeToken();

    // A build whose version cannot be read, such as one run from source, has nothing to compare.
    public bool IsAvailable(PublishedRelease? release, UpdateOptions options) =>
        release is not null
        && ReleaseVersion.TryParse(start.Version, out ReleaseVersion running)
        && release.Version > running
        && (!release.PreRelease || options.PreReleases);

    public UpdateView Describe()
    {
        UpdateStatus status = state.Current;
        UpdateOptions options = Options;
        PublishedRelease? available = IsAvailable(status.Newest, options) ? status.Newest : null;

        return new UpdateView(
            start.Version,
            kind,
            options.Check,
            options.PreReleases,
            status.LastCheckedUtc,
            status.Problem,
            available is null ? null : new AvailableRelease(available.Version.ToString(), available.PreRelease, available.PublishedUtc, available.NotesUrl),
            kind == InstallKind.Container && available is not null
                ? $"curl -fsSL https://github.com/Davicloud-NET/DDT/releases/download/v{available.Version}/install.sh | sudo sh"
                : null);
    }
}
