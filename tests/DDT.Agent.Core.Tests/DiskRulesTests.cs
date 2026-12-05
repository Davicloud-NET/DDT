// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Agent.Deployment;
using DDT.Contracts.Sequences;
using Xunit;

namespace DDT.Agent.Tests;

public sealed class DiskRulesTests
{
    private const long Gigabyte = 1024L * 1024 * 1024;

    private static readonly LocalDisk System = FakeDeploymentTools.Disk(0, 240 * Gigabyte);
    private static readonly LocalDisk Data = FakeDeploymentTools.Disk(1, 4000 * Gigabyte);
    private static readonly LocalDisk Cache = FakeDeploymentTools.Disk(2, 480 * Gigabyte);

    [Fact]
    public void SmallestPicksTheSmallestDisk() =>
        Assert.Same(System, DiskRules.Only(DiskChoice.Smallest, [Data, System, Cache]));

    [Fact]
    public void LargestPicksTheLargestDisk() =>
        Assert.Same(Data, DiskRules.Only(DiskChoice.Largest, [System, Data, Cache]));

    [Fact]
    public void AtMachinePicksOnlyAnOnlyDisk()
    {
        Assert.Same(System, DiskRules.Only(DiskChoice.AtMachine, [System]));
        Assert.Null(DiskRules.Only(DiskChoice.AtMachine, [System, Data]));
    }

    [Fact]
    public void DisksOfTheSameSizeTie()
    {
        LocalDisk twin = FakeDeploymentTools.Disk(3, 240 * Gigabyte);

        Assert.Null(DiskRules.Only(DiskChoice.Smallest, [Data, System, twin]));
        Assert.Equal([System, twin], DiskRules.Candidates(DiskChoice.Smallest, [Data, System, twin]));
        Assert.StartsWith("Disks 0 and 3 both have the smallest size,", DiskRules.TieMessage(DiskChoice.Smallest, [System, twin]), StringComparison.Ordinal);
    }

    [Fact]
    public void ATieOfThreeNamesThemAll() =>
        Assert.StartsWith(
            "Disks 0, 3 and 4 all have the largest size,",
            DiskRules.TieMessage(DiskChoice.Largest, [System, FakeDeploymentTools.Disk(3), FakeDeploymentTools.Disk(4)]),
            StringComparison.Ordinal);

    [Fact]
    public void ATieAtTheOtherEndDoesNotMatter()
    {
        LocalDisk twin = FakeDeploymentTools.Disk(3, 4000 * Gigabyte);

        Assert.Same(System, DiskRules.Only(DiskChoice.Smallest, [Data, System, twin]));
    }

    [Fact]
    public void NoDisksLeaveNothing() =>
        Assert.Empty(DiskRules.Candidates(DiskChoice.Smallest, []));
}
