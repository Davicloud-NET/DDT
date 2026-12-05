// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Contracts.Settings;
using DDT.Host.Startup;
using DDT.Server.Configuration;
using DDT.Server.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using static DDT.Server.Tests.SettingsSnapshotTests;

namespace DDT.Server.Tests.Updates;

// The updates section: checks on, pre-releases off, and a configured key wins and locks.
public sealed class UpdateSettingsTests(DdtApplication application) : IClassFixture<DdtApplication>
{
    [Fact]
    public void ChecksWithoutPreReleasesByDefault()
    {
        SettingsSnapshot snapshot = Build([]);

        Assert.True(snapshot.Updates.Check);
        Assert.False(snapshot.Updates.PreReleases);
    }

    [Fact]
    public void AConfiguredKeyWinsAndLocksItsField()
    {
        SettingsSnapshot snapshot = Build(
            [Stored(SettingsSectionNames.Updates, """{"check":true,"preReleases":true}""")],
            ("DDT:Updates:Check", "false"));

        Assert.False(snapshot.Updates.Check);
        Assert.True(snapshot.Updates.PreReleases);
        SettingLockState locked = Assert.Single(snapshot[SettingsSectionNames.Updates].Locks);
        Assert.Equal("check", locked.Field.Name);
        Assert.Equal("DDT__Updates__Check", SettingsSectionDefinition.EnvironmentVariable(locked.ConfigurationKey));
        Assert.True(locked.StoredDiffers);
    }

    [Fact]
    public void AStoredValueThatIsNoBooleanTakesItsDefault()
    {
        SettingsSnapshot snapshot = Build([Stored(SettingsSectionNames.Updates, """{"check":"maybe"}""")]);

        Assert.True(snapshot.Updates.Check);
        Assert.Equal("Check", Assert.Single(snapshot[SettingsSectionNames.Updates].Problems).Field);
    }

    [Fact]
    public void AConfiguredValueThatIsNoBooleanStopsTheStart()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new KeyValuePair<string, string?>("DDT:Updates:Check", "maybe")])
            .Build();

        IReadOnlyList<string> problems = DdtConfigurationCheck.FindProblems(
            configuration,
            new DdtOptions { StorePath = Path.Combine(Path.GetTempPath(), "ddt-check-store") },
            new HashSet<DeploymentRole> { DeploymentRole.Web });

        Assert.Contains(problems, problem => problem.StartsWith("DDT:Updates could not be read", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AnAdministratorSavesTheSectionAndItAppliesAtOnce()
    {
        SignedInClient administrator = await application.AdministratorAsync();

        SettingsSectionView<UpdateSettings> saved = await administrator.SavedAsync<UpdateSettings>(
            SettingsSectionNames.Updates,
            _ => new UpdateSettings(Check: false, PreReleases: true));

        Assert.Equal(new UpdateSettings(false, true), saved.Values);
        Assert.Null(saved.Apply);
        Assert.False(application.Services.GetRequiredService<DdtSettings>().Current.Updates.Check);
    }
}
