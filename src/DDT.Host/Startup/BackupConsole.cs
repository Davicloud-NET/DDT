// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Server.Data;

namespace DDT.Host.Startup;

// DDT.Host backup <file>: a copy of the SQLite database as it is at one moment, taken next to the running server.
// Copying the file itself could catch it halfway through a write.
public static class BackupConsole
{
    private const string Usage = "Usage: DDT.Host backup <file>, where the file doesn't exist yet.";

    public static bool Handles(string[] args) => args is ["backup", ..];

    // Tests pass configuration, so they don't read the machine's ddt.ini.
    public static int Run(string[] args, TextWriter output, IConfiguration? configuration = null)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);

        if (args is not ["backup", string target])
        {
            output.WriteLine(Usage);

            return 2;
        }

        (DatabaseProvider provider, string store) = ConsoleStore.Read(configuration);
        string file = DatabaseProviders.SqliteFileIn(store);

        string? problem = provider != DatabaseProvider.Sqlite
            ? $"The database is on {provider}, which has backup tools of its own."
            : !File.Exists(file)
                ? $"{file} doesn't exist. The server creates it at its first start."
                : File.Exists(target)
                    ? $"{target} exists already. Name a new file."
                    : null;

        if (problem is not null)
        {
            output.WriteLine(problem);

            return 1;
        }

        string copy = Path.GetFullPath(target);
        SqliteFiles.Snapshot(file, copy);

        output.WriteLine($"Copied the database to {copy}. The key ring in the store's keys folder decrypts its secrets: keep both.");

        return 0;
    }
}
