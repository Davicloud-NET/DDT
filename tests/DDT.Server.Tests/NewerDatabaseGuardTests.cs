// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Server.Data;
using DDT.Server.Updates;
using Xunit;

namespace DDT.Server.Tests;

public sealed class NewerDatabaseGuardTests
{
    private const string Version = "26.1.412+5bc1d1c1";
    private const string Backup = "/store/backups/ddt-before-20270101000000_Next.db";

    private static readonly string[] s_known = ["20261001194546_Initial", "20261114071131_AutopilotUploads"];
    private static readonly string[] s_newer = [.. s_known, "20270101000000_Next"];
    private static readonly PendingUpdate s_update = new("26.1.412", "26.1.500", "admin", DateTimeOffset.UnixEpoch);

    [Theory]
    [InlineData(DatabaseProvider.Sqlite)]
    [InlineData(DatabaseProvider.PostgreSql)]
    [InlineData(DatabaseProvider.SqlServer)]
    public void ADatabaseThisBuildKnowsGoesOn(DatabaseProvider provider) =>
        Assert.Equal(NewerDatabaseAction.GoOn, NewerDatabaseGuard.Decide(new(provider, s_known[..1], s_known, Version, MayRestore: true)).Action);

    [Theory]
    [InlineData(DatabaseProvider.PostgreSql)]
    [InlineData(DatabaseProvider.SqlServer)]
    public void ADatabaseServerANewerBuildMigratedIsRefusedWithItsOwnBackupInMind(DatabaseProvider provider)
    {
        NewerDatabaseVerdict verdict = NewerDatabaseGuard.Decide(new(provider, s_newer, s_known, Version, MayRestore: true, s_update, Backup));

        Assert.Equal(NewerDatabaseAction.Refuse, verdict.Action);
        Assert.Contains("newer DDT than 26.1.412.", verdict.Reason, StringComparison.Ordinal);
        Assert.Contains($"{provider} database server's own backup", verdict.Reason, StringComparison.Ordinal);
        Assert.Contains("20270101000000_Next", verdict.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void APostgreSqlHistoryFromBeforeTheMigrationsBecameOneIsNoNewerBuild()
    {
        string[] squashed = ["20260910210834_InitialSchema", "20260928002610_M7FlowBuilder", .. s_known];

        Assert.Equal(NewerDatabaseAction.GoOn, NewerDatabaseGuard.Decide(new(DatabaseProvider.PostgreSql, squashed, s_known, Version, MayRestore: true)).Action);
    }

    [Fact]
    public void ASqliteDatabaseWithAFailedUpdateOfThisReleaseGetsItsBackupBack()
    {
        NewerDatabaseVerdict verdict = NewerDatabaseGuard.Decide(new(DatabaseProvider.Sqlite, s_newer, s_known, Version, MayRestore: true, s_update, Backup));

        Assert.Equal(new NewerDatabaseVerdict(NewerDatabaseAction.Restore, Backup), verdict);
    }

    [Theory]
    [InlineData(false, "26.1.412", "26.1.500", Backup)]
    [InlineData(true, "26.1.411", "26.1.500", Backup)]
    [InlineData(true, "26.1.412", "26.1.412-pre", Backup)]
    [InlineData(true, "26.1.412", "26.1.500", null)]
    public void ASqliteDatabaseIsRefusedUnlessEverythingSaysRestore(bool mayRestore, string from, string to, string? backup)
    {
        PendingUpdate update = s_update with { From = from, To = to };

        NewerDatabaseVerdict verdict = NewerDatabaseGuard.Decide(new(DatabaseProvider.Sqlite, s_newer, s_known, Version, mayRestore, update, backup, "/store/backups"));

        Assert.Equal(NewerDatabaseAction.Refuse, verdict.Action);
        Assert.Contains("Backups are in /store/backups.", verdict.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void ASqliteDatabaseWithoutAPendingUpdateIsRefused() =>
        Assert.Equal(
            NewerDatabaseAction.Refuse,
            NewerDatabaseGuard.Decide(new(DatabaseProvider.Sqlite, s_newer, s_known, Version, MayRestore: true, Backup: Backup)).Action);
}
