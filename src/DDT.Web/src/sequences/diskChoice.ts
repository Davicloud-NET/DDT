// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

// How a run picks the disk it erases on a machine with several. Left out while AtMachine.
export type DiskChoice = "AtMachine" | "Smallest" | "Largest";
