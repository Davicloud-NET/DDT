// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Server.Data;

// Backup is set to restore, Reason to refuse.
public sealed record NewerDatabaseVerdict(NewerDatabaseAction Action, string? Backup = null, string? Reason = null)
{
    public static NewerDatabaseVerdict GoOn { get; } = new(NewerDatabaseAction.GoOn);
}
