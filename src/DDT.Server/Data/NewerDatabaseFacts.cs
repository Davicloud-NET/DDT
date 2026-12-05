// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Server.Updates;

namespace DDT.Server.Data;

// What NewerDatabaseGuard decides on. Backup is the newest one taken since the pending update started whose history
// this build knows entirely.
public sealed record NewerDatabaseFacts(
    DatabaseProvider Provider,
    IReadOnlyList<string> Applied,
    IReadOnlyList<string> Known,
    string Version,
    bool MayRestore,
    PendingUpdate? Update = null,
    string? Backup = null,
    string? BackupFolder = null);
