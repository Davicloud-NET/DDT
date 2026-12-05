// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

namespace DDT.Contracts.Sequences;

// How a run picks the disk it erases on a machine with several. One disk is always used.
public enum DiskChoice
{
    // A person picks it at the machine.
    AtMachine,

    Smallest,

    Largest,
}
