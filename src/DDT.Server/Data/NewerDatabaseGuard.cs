// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Core;

namespace DDT.Server.Data;

// Keeps an older build off a database that a newer one migrated: its tables and data no longer match this build.
public static class NewerDatabaseGuard
{
    public static NewerDatabaseVerdict Decide(NewerDatabaseFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);

        List<string> unknown = Unknown(facts);

        if (unknown.Count == 0)
        {
            return NewerDatabaseVerdict.GoOn;
        }

        if (facts.Backup is not null && CanRestore(facts))
        {
            return new NewerDatabaseVerdict(NewerDatabaseAction.Restore, Backup: facts.Backup);
        }

        string back = facts.Provider == DatabaseProvider.Sqlite
            ? $"put a backup back with `DDT.Host restore <file>`. Backups are in {facts.BackupFolder}."
            : $"restore the {facts.Provider} database server's own backup from before the update.";

        return new NewerDatabaseVerdict(
            NewerDatabaseAction.Refuse,
            Reason: $"The database was changed by a newer DDT than {Shown(facts.Version)}. Install that version again, or {back} " +
                $"Migrations this build doesn't know: {string.Join(", ", unknown)}.");
    }

    // The migrations that PostgreSQL databases had before they became one are older than the first one there is now.
    private static List<string> Unknown(NewerDatabaseFacts facts)
    {
        HashSet<string> known = new(facts.Known, StringComparer.Ordinal);
        string? first = facts.Known.Order(StringComparer.Ordinal).FirstOrDefault();

        return
        [
            .. facts.Applied.Where(id => !known.Contains(id)
                && !(facts.Provider == DatabaseProvider.PostgreSql && first is not null && string.CompareOrdinal(id, first) < 0)),
        ];
    }

    // Only for an update that this release started and that went to another one, which is the update that failed.
    private static bool CanRestore(NewerDatabaseFacts facts) =>
        facts.Provider == DatabaseProvider.Sqlite
        && facts.MayRestore
        && facts.Update is { } update
        && ReleaseVersion.TryParse(facts.Version, out ReleaseVersion running)
        && ReleaseVersion.TryParse(update.From, out ReleaseVersion from)
        && ReleaseVersion.TryParse(update.To, out ReleaseVersion to)
        && from == running
        && to != from;

    private static string Shown(string version) =>
        ReleaseVersion.TryParse(version, out ReleaseVersion release) ? release.ToString() : version;
}
