// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using Microsoft.Data.Sqlite;

namespace DDT.Server.Data;

// The SQLite database as it was before a build migrated it, in <store>/backups/ddt-before-<first new migration>.db.
public static class MigrationBackups
{
    public const string Pattern = "ddt-before-*.db";

    private const int Kept = 3;

    // Returns the copy, or null when it exists already: another start took it, and that one holds the older state.
    public static string? Take(string storePath, string firstPending)
    {
        string folder = SqliteFiles.BackupFolderIn(storePath);
        string copy = Path.Combine(folder, $"ddt-before-{firstPending}.db");

        if (File.Exists(copy))
        {
            return null;
        }

        Directory.CreateDirectory(folder);

        try
        {
            SqliteFiles.Snapshot(SqliteStore.PathIn(storePath), copy);
        }
        catch (SqliteException) when (File.Exists(copy))
        {
            return null;
        }

        Prune(storePath);

        return copy;
    }

    public static IEnumerable<FileInfo> In(string storePath)
    {
        DirectoryInfo folder = new(SqliteFiles.BackupFolderIn(storePath));

        return folder.Exists
            ? folder.EnumerateFiles(Pattern).OrderByDescending(file => file.LastWriteTimeUtc).ThenByDescending(file => file.Name, StringComparer.Ordinal)
            : [];
    }

    private static void Prune(string storePath)
    {
        foreach (FileInfo old in In(storePath).Skip(Kept))
        {
            old.Delete();
        }
    }
}
