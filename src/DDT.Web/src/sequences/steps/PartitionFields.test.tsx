// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

import { i18n } from "@lingui/core";
import { I18nProvider } from "@lingui/react";
import { render, screen } from "@testing-library/react";
import { useState } from "react";
import { describe, expect, it } from "vitest";

import { chooseOption, selectKey } from "@/test/aria";

import type { PartitionStep } from "../sequences";
import { newStep } from "../steps";
import { PartitionFields } from "./PartitionFields";

const catalog = { images: [], packages: [], applications: [], bundles: [], domainConfigured: null };
const findings = { problems: [], warnings: [], notes: [] };

function Partition({ onStep }: { onStep: (step: PartitionStep) => void }) {
  const [step, setStep] = useState(newStep("partition", "p") as PartitionStep);

  return (
    <I18nProvider i18n={i18n}>
      <PartitionFields
        step={step}
        sequence="Windows"
        findings={findings}
        catalog={catalog}
        onChange={(patch) => {
          setStep((before) => {
            const next = { ...before, ...patch } as PartitionStep;
            onStep(next);

            return next;
          });
        }}
      />
    </I18nProvider>
  );
}

describe("PartitionFields", () => {
  it("lets the person at the machine choose the disk until a disk choice is set", async () => {
    let last: PartitionStep | null = null;
    render(
      <Partition
        onStep={(step) => {
          last = step;
        }}
      />,
    );

    expect(selectKey(document.body, "Disk")).toHaveTextContent("Choose at the machine");
    await chooseOption(document.body, "Disk", "The smallest disk");

    expect(last).toMatchObject({ diskChoice: "Smallest" });
    expect(screen.getByText(/the run stops before it erases anything/)).toBeInTheDocument();
  });
});
