// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using Xunit;

namespace DDT.Server.Tests;

public sealed class MigrationBackupTests : IDisposable
{
    private readonly TestSqliteStore _store = new();

    private static string Last => TestSqliteStore.Known[^1];

    private static string BeforeLast => $"ddt-before-{Last}.db";

    [Fact]
    public async Task ADatabaseThatIsAboutToBeMigratedIsCopiedFirstAsItWas()
    {
        await _store.CreateAsync(TestSqliteStore.Known[^2]);

        Start();

        Assert.Equal([BeforeLast], _store.BackupNames("*"));
        string copy = Path.Combine(_store.Backups, BeforeLast);
        Assert.Equal(1L, await _store.CountAsync(copy, "SELECT COUNT(*) FROM AspNetUsers WHERE UserName = 'kept'"));
        Assert.Equal(0L, await _store.CountAsync(copy, $"SELECT COUNT(*) FROM __EFMigrationsHistory WHERE MigrationId = '{Last}'"));
    }

    [Fact]
    public async Task AStartWithNothingToMigrateTakesNoCopy()
    {
        await _store.CreateAsync();

        Start();

        Assert.Empty(_store.BackupNames("*"));
    }

    [Fact]
    public void ANewDatabaseGetsNoCopy()
    {
        Start();

        Assert.True(File.Exists(_store.Database));
        Assert.Empty(_store.BackupNames("*"));
    }

    [Fact]
    public async Task ACopyThatExistsAlreadyIsKeptAsTheOlderState()
    {
        await _store.CreateAsync(TestSqliteStore.Known[^2]);
        Directory.CreateDirectory(_store.Backups);
        string copy = Path.Combine(_store.Backups, BeforeLast);
        await File.WriteAllTextAsync(copy, "older", TestContext.Current.CancellationToken);

        Start();

        Assert.Equal("older", await File.ReadAllTextAsync(copy, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task OnlyTheNewestThreeCopiesAreKept()
    {
        await _store.CreateAsync(TestSqliteStore.Known[^2]);
        Directory.CreateDirectory(_store.Backups);
        string[] older = ["ddt-before-1.db", "ddt-before-2.db", "ddt-before-3.db"];

        for (int index = 0; index < older.Length; index++)
        {
            string file = Path.Combine(_store.Backups, older[index]);
            await File.WriteAllTextAsync(file, "older", TestContext.Current.CancellationToken);
            File.SetLastWriteTimeUtc(file, DateTime.UtcNow.AddDays(index - 10));
        }

        await File.WriteAllTextAsync(Path.Combine(_store.Backups, "ddt-newer-20260101-000000.db"), "kept", TestContext.Current.CancellationToken);

        Start();

        Assert.Equal(new[] { "ddt-before-2.db", "ddt-before-3.db", BeforeLast }.Order(StringComparer.Ordinal), _store.BackupNames("ddt-before-*.db"));
        Assert.Single(_store.BackupNames("ddt-newer-*.db"));
    }

    public void Dispose() => _store.Dispose();

    private void Start()
    {
        using SettingsApplication application = new(("DDT:StorePath", _store.Path));
        using HttpClient client = application.CreateClient();
    }
}
