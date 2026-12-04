// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Globalization;
using DDT.Server.Machines;
using DDT.Server.Updates;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DDT.Server.Data;

// Brings the tables up to date before anything else starts. The web and pxe roles and the console verbs may start
// against the same database at once: EF Core takes a lock in the database for the migration, which makes them wait.
public sealed partial class DatabaseInitializer(
    IServiceScopeFactory scopeFactory,
    DatabaseStart start,
    TimeProvider timeProvider,
    ILogger<DatabaseInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        Restored? restored;

        using (IServiceScope scope = scopeFactory.CreateScope())
        {
            DdtDbContext context = scope.ServiceProvider.GetRequiredService<DdtDbContext>();

            bool adopted = context.Database.IsSqlite()
                ? await SqliteStore.AdoptAsync(context, cancellationToken).ConfigureAwait(false)
                : context.Database.IsNpgsql() && await PostgreSqlHistory.AdoptAsync(context, cancellationToken).ConfigureAwait(false);

            if (adopted)
            {
                LogAdopted(MigrationHistory.First(context));
            }

            restored = await GuardAsync(context, cancellationToken).ConfigureAwait(false);
        }

        // Pooled connections of the file a restore moved away are gone, so the migration gets a fresh context
        using IServiceScope migrating = scopeFactory.CreateScope();
        DdtDbContext database = migrating.ServiceProvider.GetRequiredService<DdtDbContext>();

        await BackUpAsync(database, cancellationToken).ConfigureAwait(false);

        LogApplyingMigrations();
        await database.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
        LogMigrationsApplied();

        if (restored is not null)
        {
            await RecordAsync(database, restored, cancellationToken).ConfigureAwait(false);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    // The SQLite store, or null for a database server and for a store whose file doesn't exist yet.
    private static string? SqliteStoreOf(DdtDbContext context)
    {
        string file = context.Database.IsSqlite() ? context.Database.GetDbConnection().DataSource : string.Empty;

        return File.Exists(file) ? Path.GetDirectoryName(Path.GetFullPath(file)) : null;
    }

    private static DatabaseProvider ProviderOf(DdtDbContext context) =>
        context.Database.IsSqlite() ? DatabaseProvider.Sqlite
        : context.Database.IsNpgsql() ? DatabaseProvider.PostgreSql
        : DatabaseProvider.SqlServer;

    private async Task<Restored?> GuardAsync(DdtDbContext context, CancellationToken cancellationToken)
    {
        DatabaseProvider provider = ProviderOf(context);
        string? store = SqliteStoreOf(context);

        if (provider == DatabaseProvider.Sqlite && store is null)
        {
            return null;
        }

        List<string> applied = [.. await context.Database.GetAppliedMigrationsAsync(cancellationToken).ConfigureAwait(false)];
        List<string> known = [.. context.Database.GetMigrations()];

        if (applied.TrueForAll(known.Contains))
        {
            return null;
        }

        PendingUpdate? update = store is not null && start.MayRestore
            ? await PendingUpdateFile.ReadAsync(store, logger, cancellationToken).ConfigureAwait(false)
            : null;

        NewerDatabaseVerdict verdict = NewerDatabaseGuard.Decide(new NewerDatabaseFacts(
            provider,
            applied,
            known,
            start.Version,
            start.MayRestore,
            update,
            store is not null && update is not null ? RestorableBackup.Find(store, update, known) : null,
            store is null ? null : SqliteFiles.BackupFolderIn(store)));

        return verdict switch
        {
            { Action: NewerDatabaseAction.Refuse, Reason: { } reason } => throw new InvalidOperationException(reason),
            { Action: NewerDatabaseAction.Restore, Backup: { } backup } when store is not null => Restore(store, backup),
            _ => null,
        };
    }

    private Restored Restore(string store, string backup)
    {
        string stamp = timeProvider.GetUtcNow().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        string kept = Path.Combine(SqliteFiles.BackupFolderIn(store), $"ddt-newer-{stamp}.db");

        SqliteFiles.PutBack(store, backup, kept);

        // It is the database now. Left there, the next try of the same update would skip its own backup.
        File.Delete(backup);
        LogRestored(backup, kept);

        return new Restored(store, kept);
    }

    // Only a database that has tables and is about to change: a new one has nothing to lose.
    private async Task BackUpAsync(DdtDbContext context, CancellationToken cancellationToken)
    {
        if (SqliteStoreOf(context) is not { } store
            || !(await context.Database.GetAppliedMigrationsAsync(cancellationToken).ConfigureAwait(false)).Any())
        {
            return;
        }

        if ((await context.Database.GetPendingMigrationsAsync(cancellationToken).ConfigureAwait(false)).FirstOrDefault() is { } firstPending
            && MigrationBackups.Take(store, firstPending) is { } copy)
        {
            LogBackedUp(copy);
        }
    }

    private async Task RecordAsync(DdtDbContext context, Restored restored, CancellationToken cancellationToken)
    {
        context.AuditEvents.Add(AuditEvents.Create(
            AuditActions.DatabaseRestored,
            null,
            Actor.Nobody,
            timeProvider.GetUtcNow(),
            $"Put back the database from before an update that didn't go through. The one the newer build left is kept as {restored.Kept}."));

        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        PendingUpdateFile.Delete(restored.Store);
    }

    [LoggerMessage(EventId = 100, Level = LogLevel.Information, Message = "Applying database migrations")]
    private partial void LogApplyingMigrations();

    [LoggerMessage(EventId = 101, Level = LogLevel.Information, Message = "Database migrations applied")]
    private partial void LogMigrationsApplied();

    [LoggerMessage(EventId = 103, Level = LogLevel.Information, Message = "The database has its tables from an earlier build. Its migrations go on from {Migration}")]
    private partial void LogAdopted(string migration);

    [LoggerMessage(EventId = 104, Level = LogLevel.Information, Message = "Copied the database to {Copy} before migrating it")]
    private partial void LogBackedUp(string copy);

    [LoggerMessage(EventId = 105, Level = LogLevel.Warning, Message = "A newer build had changed the database. Put back {Backup}, and kept the newer database as {Kept}")]
    private partial void LogRestored(string backup, string kept);

    private sealed record Restored(string Store, string Kept);
}
