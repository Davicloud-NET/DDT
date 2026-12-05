// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Server.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DDT.Server.Tests;

// A store folder with a SQLite database in any state of its migrations, for tests of what a start does with it.
public sealed class TestSqliteStore : IDisposable
{
    public const string FutureMigration = "29991231000000_FromANewerBuild";

    public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ddt-store-" + Guid.NewGuid().ToString("N"));

    public string Database => System.IO.Path.Combine(Path, "ddt.db");

    public string Backups => System.IO.Path.Combine(Path, "backups");

    public static IReadOnlyList<string> Known { get; } = SqliteFiles.KnownMigrations();

    // Migrates a new database up to the migration named, all of them without one, and stores a user named kept.
    public async Task CreateAsync(string? lastMigration = null)
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        Directory.CreateDirectory(Path);

        await using (SqliteDdtDbContext context = Context(Database))
        {
            await context.GetService<IMigrator>().MigrateAsync(lastMigration, cancellationToken);
            context.Users.Add(new DdtUser { UserName = "kept", NormalizedUserName = "KEPT", CreatedUtc = DateTimeOffset.UtcNow });
            await context.SaveChangesAsync(cancellationToken);
        }

        ClearPool(Database);
    }

    // What a newer build leaves: a migration this one doesn't know.
    public Task AddFutureMigrationAsync() =>
        ExecuteAsync($"INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('{FutureMigration}', '10.0.0')");

    public async Task ExecuteAsync(string sql)
    {
        await using (SqliteConnection connection = new($"Data Source={Database};Pooling=False"))
        {
            await connection.OpenAsync(TestContext.Current.CancellationToken);
            await using SqliteCommand command = connection.CreateCommand();
            command.CommandText = sql;
            await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
        }
    }

    public async Task<long> CountAsync(string file, string sql)
    {
        await using SqliteConnection connection = new($"Data Source={file};Mode=ReadOnly;Pooling=False");
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;

        return (long)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken) ?? 0L);
    }

    public string[] BackupNames(string pattern) =>
        Directory.Exists(Backups) ? [.. Directory.GetFiles(Backups, pattern).Select(System.IO.Path.GetFileName).OfType<string>().Order(StringComparer.Ordinal)] : [];

    public void Dispose()
    {
        ClearPool(Database);

        for (int attempt = 0; Directory.Exists(Path); attempt++)
        {
            try
            {
                Directory.Delete(Path, recursive: true);
            }
            catch (IOException) when (attempt < 500)
            {
                Thread.Sleep(10);
            }
        }
    }

    // Only this file's pool: clearing every pool disposes connections other test classes are opening at that moment.
    public static void ClearPool(string file)
    {
        using SqliteConnection connection = new($"Data Source={file}");
        SqliteConnection.ClearPool(connection);
    }

    private static SqliteDdtDbContext Context(string file)
    {
        ServiceCollection services = new();
        services.AddOptions<IdentityOptions>().Configure(options => options.Stores.SchemaVersion = IdentitySchemaVersions.Version3);
        DbContextOptionsBuilder<SqliteDdtDbContext> options = new DbContextOptionsBuilder<SqliteDdtDbContext>()
            .UseApplicationServiceProvider(services.BuildServiceProvider());
        options.UseDdtSqlite(file);

        return new SqliteDdtDbContext(options.Options);
    }
}
