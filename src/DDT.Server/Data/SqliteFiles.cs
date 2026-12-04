// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DDT.Server.Data;

// Copies of the SQLite database: taking one, reading its migrations, putting it back. Copying the file itself could
// catch it halfway through a write.
public static class SqliteFiles
{
    private static readonly string[] s_companions = ["-wal", "-shm"];

    public static string BackupFolderIn(string storePath) => Path.Combine(storePath, "backups");

    public static void Snapshot(string database, string copy)
    {
        using SqliteConnection connection = Open(database);
        using SqliteCommand vacuum = connection.CreateCommand();
        vacuum.CommandText = "VACUUM INTO $copy";
        vacuum.Parameters.AddWithValue("$copy", copy);
        vacuum.ExecuteNonQuery();
    }

    public static IReadOnlyList<string> KnownMigrations()
    {
        using SqliteDdtDbContext context = new SqliteDdtDbContextFactory().CreateDbContext([]);

        return [.. context.Database.GetMigrations()];
    }

    // The migration ids a file's history names. Throws SqliteException for a file that is no SQLite database.
    public static IReadOnlyList<string> History(string database)
    {
        using SqliteConnection connection = Open(database);
        using SqliteCommand exists = connection.CreateCommand();
        exists.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = '__EFMigrationsHistory'";

        if (Convert.ToInt64(exists.ExecuteScalar(), System.Globalization.CultureInfo.InvariantCulture) == 0)
        {
            return [];
        }

        using SqliteCommand read = connection.CreateCommand();
        read.CommandText = "SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId";
        using SqliteDataReader reader = read.ExecuteReader();
        List<string> ids = [];

        while (reader.Read())
        {
            ids.Add(reader.GetString(0));
        }

        return ids;
    }

    // Moves the store's database to keptAs and copies the backup in its place. The log files move with the database:
    // without them it would lose its last writes, and next to the copy they would corrupt it.
    public static void PutBack(string storePath, string backup, string keptAs)
    {
        string database = SqliteStore.PathIn(storePath);

        using (SqliteConnection pooled = new($"Data Source={database}"))
        {
            SqliteConnection.ClearPool(pooled);
        }

        Directory.CreateDirectory(Path.GetDirectoryName(keptAs) ?? storePath);

        if (File.Exists(database))
        {
            File.Move(database, keptAs);
        }

        foreach (string companion in s_companions.Where(companion => File.Exists(database + companion)))
        {
            File.Move(database + companion, keptAs + companion);
        }

        File.Copy(backup, database);
    }

    private static SqliteConnection Open(string database)
    {
        SqliteConnection connection = new($"Data Source={database};Mode=ReadOnly;Pooling=False");
        connection.Open();

        return connection;
    }
}
