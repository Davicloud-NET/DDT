// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

import { Trans, useLingui } from "@lingui/react/macro";

import { ChoiceSetting } from "../fields/ChoiceSetting";
import type { Findings } from "../problems";
import type { StepPatch } from "../sequenceEdits";
import type { DiskChoice } from "../diskChoice";

// Which disk a run erases on a machine with several.
export function DiskChoiceSetting({
  value,
  findings,
  onChange,
}: {
  value: DiskChoice | undefined;
  findings: Findings;
  onChange: (patch: StepPatch, chosen?: boolean) => void;
}) {
  const { t } = useLingui();

  return (
    <ChoiceSetting
      label={<Trans>Disk</Trans>}
      field="diskChoice"
      findings={findings}
      hint={
        <Trans>
          With several disks of the chosen size, the run stops before it erases anything.
        </Trans>
      }
      value={value ?? "AtMachine"}
      choices={[
        { id: "AtMachine", label: t`Choose at the machine` },
        { id: "Smallest", label: t`The smallest disk` },
        { id: "Largest", label: t`The largest disk` },
      ]}
      onChange={(diskChoice) => {
        onChange({ diskChoice: diskChoice as DiskChoice }, true);
      }}
    />
  );
}
