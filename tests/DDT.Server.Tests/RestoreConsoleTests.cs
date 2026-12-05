// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Host.Startup;
using DDT.Server.Data;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DDT.Server.Tests;

public sealed class RestoreConsoleTests : IDisposable
{
    private readonly TestSqliteStore _store = new();
    private readonly StringWriter _output = new();

    private string Copy => Path.Combine(_store.Path, "copy.db");

    [Fact]
    public async Task ABackupGoesBackAsTheDatabaseAndTheOneItReplacesIsKept()
    {
        await _store.CreateAsync();
        SqliteFiles.Snapshot(_store.Database, Copy);
        await _store.ExecuteAsync("DELETE FROM AspNetUsers WHERE UserName = 'kept'");

        Assert.Equal(0, Run(Copy));

        Assert.Equal(1L, await _store.CountAsync(_store.Database, "SELECT COUNT(*) FROM AspNetUsers WHERE UserName = 'kept'"));
        string replaced = Assert.Single(_store.BackupNames("ddt-replaced-*.db"));
        Assert.Equal(0L, await _store.CountAsync(Path.Combine(_store.Backups, replaced), "SELECT COUNT(*) FROM AspNetUsers WHERE UserName = 'kept'"));
        Assert.Contains("key ring", _output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ABackupANewerBuildMigratedIsRefused()
    {
        await _store.CreateAsync();
        await _store.AddFutureMigrationAsync();
        SqliteFiles.Snapshot(_store.Database, Copy);

        Assert.Equal(1, Run(Copy));

        Assert.Contains(TestSqliteStore.FutureMigration, _output.ToString(), StringComparison.Ordinal);
        Assert.Empty(_store.BackupNames("*"));
    }

    [Fact]
    public async Task AFileThatIsNoDatabaseIsRefused()
    {
        await _store.CreateAsync();
        await File.WriteAllTextAsync(Copy, "no database here, just text that fills the header of a page", TestContext.Current.CancellationToken);

        Assert.Equal(1, Run(Copy));
        Assert.Contains("isn't a SQLite database", _output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void AMissingFileIsRefused()
    {
        Assert.Equal(1, Run(Copy));
        Assert.Contains("doesn't exist", _output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void ADatabaseServerIsLeftToItsOwnTools()
    {
        Assert.Equal(1, Run(Copy, ("ConnectionStrings:ddtdb", "Host=db;Database=ddt")));
        Assert.Contains("PostgreSql", _output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ARunningServiceIsNeverPulledFromUnder()
    {
        await _store.CreateAsync();
        SqliteFiles.Snapshot(_store.Database, Copy);

        Assert.Equal(1, RestoreConsole.Run(["restore", Copy], _output, Configuration(), () => true));
        Assert.Contains("service runs", _output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void WithoutAFileItPrintsTheUsage()
    {
        Assert.Equal(2, RestoreConsole.Run(["restore"], _output, Configuration(), () => false));
        Assert.StartsWith("Usage", _output.ToString(), StringComparison.Ordinal);
    }

    public void Dispose()
    {
        _output.Dispose();
        _store.Dispose();
    }

    private int Run(string file, params (string Key, string Value)[] settings) =>
        RestoreConsole.Run(["restore", file], _output, Configuration(settings), () => false);

    private IConfiguration Configuration(params (string Key, string Value)[] settings) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection([new("DDT:StorePath", _store.Path), .. settings.Select(setting => new KeyValuePair<string, string?>(setting.Key, setting.Value))])
            .Build();
}
