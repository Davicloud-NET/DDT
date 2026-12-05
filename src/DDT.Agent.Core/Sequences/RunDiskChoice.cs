// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using DDT.Agent.Deployment;
using DDT.Contracts.Agents;
using DDT.Contracts.Sequences;
using DDT.Core.Disks;

namespace DDT.Agent.Sequences;

// Picks the disk a fresh run erases, and checks it against the run before anything on it is erased.
internal sealed class RunDiskChoice(IDisks machineDisks, IRawDisks? rawDisks)
{
    public const string NoRawDisksMessage = "This boot environment writes no raw disk images, so the run cannot start in it.";

    public async Task<LocalDisk> ChooseAsync(RunSession session, LocalDisk? confirmedDisk, RunInventory inventory, CancellationToken cancellationToken)
    {
        AgentRun run = session.Run;
        IReadOnlyList<LocalDisk> disks = await machineDisks.ListDisksAsync(cancellationToken).ConfigureAwait(false);
        LocalDisk disk = Select(run.DiskNumber, confirmedDisk, disks, session.Environment, SequenceTree.DiskRule(run.Sequence));
        IReadOnlyList<SequenceStep> steps = inventory.Steps;
        IReadOnlyList<AgentRunImage> rawImages = inventory.RawImages;

        if (steps.Any(step => step.IsContainer))
        {
            RunDiskSpace.CheckTree(run, disk, rawImages.Count > 0);
        }
        else if (rawImages.Count == 0)
        {
            RunDiskSpace.CheckList(run, disk, inventory.Images, steps.OfType<PartitionStep>().FirstOrDefault());
        }
        else
        {
            RunDiskSpace.CheckRaw(run, disk, rawImages[0], steps.Any(step => step is WriteCloudInitSeedStep));
        }

        if (rawImages.Count > 0)
        {
            using IRawDisk raw = (rawDisks ?? throw new DeploymentStepException(NoRawDisksMessage)).Open(disk);

            if (raw.SectorSize != GptLayout.SectorSize)
            {
                throw new DeploymentStepException($"Disk {disk.Number} {WriteRawImageStepRunner.FourKilobyteSectorsMessage}");
            }
        }

        return disk;
    }

    // Disk numbers can change when the machine starts again. So a disk chosen at the machine only counts while it's the
    // exact disk confirmed in this process. Without one, the sequence's disk choice picks.
    private static LocalDisk Select(
        int? diskNumber,
        LocalDisk? confirmedDisk,
        IReadOnlyList<LocalDisk> disks,
        AgentEnvironment environment,
        DiskChoice rule)
    {
        if (diskNumber is { } number)
        {
            if (confirmedDisk is null || confirmedDisk.Number != number)
            {
                throw new DeploymentStepException(
                    $"Disk {number} was chosen before the agent started again, and disk numbers can change when a machine restarts, " +
                    "so nothing was erased. Choose the sequence and the disk again at this machine.");
            }

            LocalDisk disk = disks.FirstOrDefault(candidate => candidate.Number == number)
                ?? throw new DeploymentStepException(
                    $"Disk {number}, chosen at this machine, is not a disk DDT can install on now. Restart the machine from the network and choose again.");

            if (!disk.IsSameDiskAs(confirmedDisk))
            {
                throw new DeploymentStepException(
                    $"Disk {number} is no longer the disk chosen at this machine ({confirmedDisk.DisplayModel}, " +
                    $"{ByteSize.Format(confirmedDisk.SizeBytes)}), so nothing was erased. Choose the sequence and the disk again at this machine.");
            }

            return disk;
        }

        if (disks.Count == 0)
        {
            throw new DeploymentStepException(EnvironmentTexts.NoDisk(environment));
        }

        return DiskRules.Candidates(rule, disks) switch
        {
            [var only] => only,
            var tied when rule != DiskChoice.AtMachine => throw new DiskChoiceException(DiskRules.TieMessage(rule, tied)),
            _ => throw new DiskChoiceException(SequenceRunner.SeveralDisksMessage),
        };
    }
}
