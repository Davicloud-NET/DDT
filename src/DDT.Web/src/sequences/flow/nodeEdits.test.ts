// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

import { describe, expect, it } from "vitest";

import type { PartitionStep, RebootStep } from "../sequences";
import { newStep } from "../steps";
import { patchedNode } from "./nodeEdits";

describe("patchedNode", () => {
  it("gives an erasing step a disk choice it didn't have, and no other kind one", () => {
    const partition = newStep("partition", "p") as PartitionStep;
    const reboot = newStep("reboot", "r") as RebootStep;

    expect(patchedNode(partition, { diskChoice: "Largest" })).toMatchObject({
      diskChoice: "Largest",
    });
    expect(patchedNode(reboot, { diskChoice: "Largest" })).toBe(reboot);
  });
});
