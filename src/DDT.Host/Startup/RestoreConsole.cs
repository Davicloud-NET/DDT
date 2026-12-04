// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Globalization;
using DDT.Core.Windows;
using DDT.Server.Data;
using Microsoft.Data.Sqlite;

namespace DDT.Host.Startup;

// DDT.Host restore <file>: puts a backup back as the SQLite database, with the server stopped. The database it replaces
// is kept in the store's backups folder.
public static class RestoreConsole
{
    private const string Usage = "Usage: DDT.Host restore <file>, where the file is a backup of the database.";

    public static bool Handles(string[] args) => args is ["restore", ..];

    // Tests pass configuration, so they don't read the machine's ddt.ini, and whether the service runs.
    public static int Run(string[] args, TextWriter output, IConfiguration? configuration = null, Func<bool>? serviceRuns = null)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);

        if (args is not ["restore", string source])
        {
            output.WriteLine(Usage);

            return 2;
        }

        (DatabaseProvider provider, string store) = ConsoleStore.Read(configuration);
        string backup = Path.GetFullPath(source);
        string database = Path.GetFullPath(DatabaseProviders.SqliteFileIn(store));
        serviceRuns ??= () => WindowsServices.State("DDT").Running;

        string? problem = provider != DatabaseProvider.Sqlite
            ? $"The database is on {provider}. Restore it with the database server's own tools."
            : Problem(backup, database, serviceRuns);

        if (problem is not null)
        {
            output.WriteLine(problem);

            return 1;
        }

        bool replaces = File.Exists(database);
        string stamp = TimeProvider.System.GetUtcNow().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        string kept = Path.Combine(SqliteFiles.BackupFolderIn(store), $"ddt-replaced-{stamp}.db");
        SqliteFiles.PutBack(store, backup, kept);

        output.WriteLine(
            $"Put {backup} back as the database{(replaces ? $" and kept the one it replaced as {kept}" : string.Empty)}. " +
            "The key ring in the store's keys folder must be the one the backup was made with.");

        return 0;
    }

    private static string? Problem(string backup, string database, Func<bool> serviceRuns)
    {
        if (!File.Exists(backup))
        {
            return $"{backup} doesn't exist.";
        }

        if (string.Equals(backup, database, StringComparison.OrdinalIgnoreCase))
        {
            return $"{backup} is the database itself. Name a backup.";
        }

        return serviceRuns() ? "The DDT service runs. Stop it, restore, and start it again." : Unusable(backup);
    }

    private static string? Unusable(string backup)
    {
        IReadOnlyList<string> history;

        try
        {
            history = SqliteFiles.History(backup);
        }
        catch (SqliteException)
        {
            return $"{backup} isn't a SQLite database.";
        }

        IReadOnlyList<string> known = SqliteFiles.KnownMigrations();
        List<string> unknown = [.. history.Where(id => !known.Contains(id))];

        return history.Count == 0
            ? $"{backup} isn't a DDT database: it has no migration history."
            : unknown.Count > 0
                ? $"{backup} was changed by a newer DDT than {HostVersion.Informational}. This build doesn't know its migrations {string.Join(", ", unknown)}."
                : null;
    }
}
