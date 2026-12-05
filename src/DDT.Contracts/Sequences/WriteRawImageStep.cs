// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using System.Text.Json.Serialization;

namespace DDT.Contracts.Sequences;

// Writes a raw disk image from the library, such as a Linux distribution's cloud image, over the whole disk.
public sealed record WriteRawImageStep : SequenceStep
{
    public required Guid ImageId { get; init; }

    // Version 9 unless AtMachine. Left out of the JSON while AtMachine.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public DiskChoice DiskChoice { get; init; }

    [JsonIgnore]
    public override SequencePhase? RequiredPhase => SequencePhase.LinuxBoot;

    [JsonIgnore]
    public override bool ErasesDisk => true;

    [JsonIgnore]
    public override DiskChoice DiskRule => DiskChoice;

    [JsonIgnore]
    public override int MinimumVersion => DiskChoice == DiskChoice.AtMachine ? 4 : 9;
}
