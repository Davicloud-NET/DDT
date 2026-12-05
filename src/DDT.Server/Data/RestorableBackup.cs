// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Server.Updates;
using Microsoft.Data.Sqlite;

namespace DDT.Server.Data;

// The backup a failed update leaves for the release it came from: taken since the update started, by the build it
// went to, of a database this release can run on.
public static class RestorableBackup
{
    public static string? Find(string storePath, PendingUpdate update, IReadOnlyCollection<string> known)
    {
        ArgumentNullException.ThrowIfNull(update);

        return MigrationBackups.In(storePath)
            .Where(file => file.LastWriteTimeUtc >= update.StartedUtc.UtcDateTime)
            .Select(file => file.FullName)
            .FirstOrDefault(file => IsKnown(file, known));
    }

    public static bool IsKnown(string file, IReadOnlyCollection<string> known)
    {
        ArgumentNullException.ThrowIfNull(known);

        try
        {
            IReadOnlyList<string> history = SqliteFiles.History(file);

            return history.Count > 0 && history.All(known.Contains);
        }
        catch (SqliteException)
        {
            return false;
        }
    }
}
