// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Globalization;
using DDT.Contracts.Sequences;

namespace DDT.Agent.Deployment;

// Which of the disks DDT could install on a disk choice leaves. Sizes count to the byte, so equal disks tie.
public static class DiskRules
{
    public static IReadOnlyList<LocalDisk> Candidates(DiskChoice rule, IReadOnlyList<LocalDisk> disks)
    {
        ArgumentNullException.ThrowIfNull(disks);

        if (disks.Count == 0)
        {
            return disks;
        }

        return rule switch
        {
            DiskChoice.AtMachine => disks,
            DiskChoice.Smallest => [.. disks.Where(disk => disk.SizeBytes == disks.Min(other => other.SizeBytes))],
            DiskChoice.Largest => [.. disks.Where(disk => disk.SizeBytes == disks.Max(other => other.SizeBytes))],
            _ => throw new ArgumentOutOfRangeException(nameof(rule), rule, "Unknown disk choice."),
        };
    }

    // The disk the rule picks by itself, or null when someone has to choose.
    public static LocalDisk? Only(DiskChoice rule, IReadOnlyList<LocalDisk> disks) =>
        Candidates(rule, disks) is [var disk] ? disk : null;

    public static string TieMessage(DiskChoice rule, IReadOnlyList<LocalDisk> tied)
    {
        ArgumentNullException.ThrowIfNull(tied);

        string size = rule == DiskChoice.Largest ? "largest" : "smallest";
        string[] numbers = [.. tied.Select(disk => disk.Number.ToString(CultureInfo.InvariantCulture))];
        string disks = $"{string.Join(", ", numbers[..^1])} and {numbers[^1]}";
        string which = numbers.Length == 2 ? "both" : "all";

        return $"Disks {disks} {which} have the {size} size, so the disk choice can't pick one, and nothing was erased. " +
            "Sign in at the machine to choose the disk.";
    }

    public static string Note(DiskChoice rule) => rule switch
    {
        DiskChoice.Smallest => " (the smallest disk)",
        DiskChoice.Largest => " (the largest disk)",
        _ => "",
    };
}
