// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts.Messages;

namespace DDT.Contracts.Server;

// What the server knows about newer releases. Command is the line that upgrades a container install, and null otherwise.
public sealed record UpdateView(
    string CurrentVersion,
    InstallKind InstallKind,
    bool CheckEnabled,
    bool PreReleases,
    DateTimeOffset? LastCheckedUtc,
    ServerMessage? CheckProblem,
    AvailableRelease? Available,
    string? Command);
