// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

import { Trans } from "@lingui/react/macro";

import type { DeploymentOptionsView } from "@/deployments/deployments";
import { startNotice, startsIn } from "@/machines/bootEnvironment";
import { machineLabel, type MachineSummary } from "@/machines/machines";
import { linuxBootRefusal, type SecureBootRisk } from "@/machines/secureBoot";
import type { SequenceSummary } from "@/sequences/sequences";
import { Notice } from "@/ui/Notice";

import { hardwareText, lastSeenText, pendingConsequence, warningsText } from "./assignText";

interface AssignConsequencesProps {
  machine: MachineSummary;
  sequence: SequenceSummary | null;
  erases: boolean;
  severalDisks: boolean;
  risk: SecureBootRisk | null;
  // The id of the warning that describes the allowance checkbox.
  warningId: string;
  // Undefined until the deployment settings loaded.
  options: DeploymentOptionsView | undefined;
  // On the server's clock.
  now: number;
}

// What the assignment does to this machine: its disk, Secure Boot, the boot environment it restarts into, Windows, and
// for a waiting machine whether the assignment also authorizes it.
export function AssignConsequences({
  machine,
  sequence,
  erases,
  severalDisks,
  risk,
  warningId,
  options,
  now,
}: AssignConsequencesProps) {
  const label = machineLabel(machine);
  const sequenceName = sequence?.name ?? "";
  // A Linux sequence starts in the Linux boot environment, which this machine's firmware may refuse.
  const refused =
    sequence !== null && startsIn(sequence) === "LinuxBoot"
      ? linuxBootRefusal(machine, options?.linuxShimSignedUnder, options?.bootEnvironments)
      : null;
  // A machine that is not started there is not restarted for it either, and the refusal says so.
  const start = refused === null ? startNotice(machine, sequence, options?.bootEnvironments) : null;

  return (
    <div className="flex flex-col gap-2">
      {sequence !== null ? (
        erases ? (
          <Notice tone="attention">
            <Trans>
              {sequenceName} erases all data on the disk of {label}.
            </Trans>
          </Notice>
        ) : (
          <p>
            <Trans>
              {sequenceName} does not erase the disk of {label}.
            </Trans>
          </p>
        )
      ) : null}
      {risk !== null ? (
        <Notice tone="attention">
          <span id={warningId}>{risk.warning}</span>
        </Notice>
      ) : null}
      {start !== null ? (
        start.warning ? (
          <Notice tone="attention">{start.text}</Notice>
        ) : (
          <p>{start.text}</p>
        )
      ) : null}
      {refused !== null ? <Notice tone="attention">{refused}</Notice> : null}
      {sequence?.continuesInWindows === true ? (
        <p>
          <Trans>The run goes on in the installed Windows.</Trans>
        </p>
      ) : null}
      {sequence?.continuesInLinux === true ? (
        <p>
          <Trans>The run goes on in the installed Linux.</Trans>
        </p>
      ) : null}
      {sequence !== null && sequence.warningCount > 0 ? <p>{warningsText(sequence)}</p> : null}
      <p className="type-small text-muted">{hardwareText(machine)}</p>
      {erases && severalDisks ? <SeveralDisks sequence={sequence} /> : null}
      {erases && machine.eligibleDiskCount === 0 ? (
        <Notice tone="fail">
          <Trans>The machine reported no disk DDT can install on, so the run will fail.</Trans>
        </Notice>
      ) : null}
      {machine.state === "Pending" ? (
        <>
          <p>{lastSeenText(machine, now)}</p>
          {options !== undefined ? <p>{pendingConsequence(machine, options, now)}</p> : null}
        </>
      ) : null}
    </div>
  );
}

// A disk choice picks one of several disks. Without one, someone has to choose at the machine.
function SeveralDisks({ sequence }: { sequence: SequenceSummary | null }) {
  switch (sequence?.diskChoice ?? "AtMachine") {
    case "Smallest":
      return (
        <p>
          <Trans>This machine has more than one disk. The run erases the smallest.</Trans>
        </p>
      );
    case "Largest":
      return (
        <p>
          <Trans>This machine has more than one disk. The run erases the largest.</Trans>
        </p>
      );
    default:
      return (
        <Notice tone="fail">
          <Trans>
            This machine has more than one disk. Sign in at it and choose the disk there.
          </Trans>
        </Notice>
      );
  }
}
