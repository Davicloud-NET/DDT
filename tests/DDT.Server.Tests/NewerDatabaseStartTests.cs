// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Host.Startup;
using DDT.Server.Data;
using DDT.Server.Machines;
using DDT.Server.Updates;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DDT.Server.Tests;

// A database that a newer build migrated, as a failed update leaves it when the older release comes back.
public sealed class NewerDatabaseStartTests : IDisposable
{
    private readonly TestSqliteStore _store = new();

    private string Backup => Path.Combine(_store.Backups, $"ddt-before-{TestSqliteStore.FutureMigration}.db");

    [Fact]
    public async Task AStartOnADatabaseANewerBuildMigratedIsRefused()
    {
        await _store.CreateAsync();
        await _store.AddFutureMigrationAsync();

        using SettingsApplication application = new(("DDT:StorePath", _store.Path));
        InvalidOperationException refusal = Assert.Throws<InvalidOperationException>(() => application.CreateClient());

        Assert.Contains("changed by a newer DDT", refusal.Message, StringComparison.Ordinal);
        Assert.Contains("DDT.Host restore", refusal.Message, StringComparison.Ordinal);
        Assert.Contains(_store.Backups, refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AFailedUpdateOfThisReleaseGetsItsBackupPutBack()
    {
        await LeaveFailedUpdateAsync(HostVersion.Informational);

        using (SettingsApplication application = new(("DDT:StorePath", _store.Path)))
        {
            using HttpClient client = application.CreateClient();

            Assert.Equal(
                [AuditActions.DatabaseRestored],
                await application.QueryAsync(database => database.AuditEvents.Where(audit => audit.Action == AuditActions.DatabaseRestored)
                    .Select(audit => audit.Action).ToListAsync(TestContext.Current.CancellationToken)));
        }

        TestSqliteStore.ClearPool(_store.Database);
        Assert.Equal(0L, await _store.CountAsync(_store.Database, $"SELECT COUNT(*) FROM __EFMigrationsHistory WHERE MigrationId = '{TestSqliteStore.FutureMigration}'"));
        Assert.Equal(1L, await _store.CountAsync(_store.Database, "SELECT COUNT(*) FROM AspNetUsers WHERE UserName = 'kept'"));
        string newer = Assert.Single(_store.BackupNames("ddt-newer-*.db"));
        Assert.Equal(1L, await _store.CountAsync(Path.Combine(_store.Backups, newer), $"SELECT COUNT(*) FROM __EFMigrationsHistory WHERE MigrationId = '{TestSqliteStore.FutureMigration}'"));
        Assert.False(File.Exists(PendingUpdateFile.PathIn(_store.Path)));
        Assert.Empty(_store.BackupNames(MigrationBackups.Pattern));
    }

    [Fact]
    public async Task AnUpdateThatAnotherReleaseStartedPutsNothingBack()
    {
        await LeaveFailedUpdateAsync("1.0.0");

        using SettingsApplication application = new(("DDT:StorePath", _store.Path));
        Assert.Throws<InvalidOperationException>(() => application.CreateClient());

        Assert.Empty(_store.BackupNames("ddt-newer-*.db"));
        Assert.True(File.Exists(PendingUpdateFile.PathIn(_store.Path)));
    }

    [Fact]
    public async Task AConsoleVerbNeverPutsABackupBack()
    {
        await LeaveFailedUpdateAsync(HostVersion.Informational);
        using StringWriter output = new();
        Dictionary<string, string?> settings = new() { ["DDT:StorePath"] = _store.Path, ["ConnectionStrings:ddtdb"] = string.Empty };

        InvalidOperationException refusal = await Assert.ThrowsAsync<InvalidOperationException>(() => SettingsConsole.RunAsync(["settings", "trust-local-proxy"], output, settings));

        Assert.Contains("changed by a newer DDT", refusal.Message, StringComparison.Ordinal);
        Assert.Empty(_store.BackupNames("ddt-newer-*.db"));
        Assert.True(File.Exists(PendingUpdateFile.PathIn(_store.Path)));
    }

    public void Dispose() => _store.Dispose();

    // The release from went to another one, whose start copied the database and migrated it, and then failed.
    private async Task LeaveFailedUpdateAsync(string from)
    {
        DateTimeOffset started = DateTimeOffset.UtcNow.AddHours(-1);
        await _store.CreateAsync();
        Directory.CreateDirectory(_store.Backups);
        SqliteFiles.Snapshot(_store.Database, Backup);
        await _store.AddFutureMigrationAsync();
        await PendingUpdateFile.WriteAsync(_store.Path, new PendingUpdate(from, "99.1.1", "admin", started), TestContext.Current.CancellationToken);
    }
}
