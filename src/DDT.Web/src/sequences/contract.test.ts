// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

import { describe, expect, it } from "vitest";

import everyNodeJson from "@/test/fixtures/every-node.sequence.json";
import everyStep from "@/test/fixtures/every-step.sequence.json";
import installLinux from "@/test/fixtures/install-linux.sequence.json";
import fixture from "@/test/fixtures/install-windows.sequence.json";

import { insertNode } from "./flow/flowEdits";
import { requiredVersion, walk } from "./flow/flowTree";
import type { ConditionNode } from "./sequenceConditions";
import {
  SEQUENCE_VERSION,
  type AccountReference,
  type InputAsk,
  type InputDeclaration,
  type InputKind,
  type SequenceDefinition,
  type SequencePhase,
  type SequenceStep,
  type SequenceTemplate,
  type ShareConnection,
  type VariableDeclaration,
} from "./sequences";
import {
  allConditionOperators,
  conditionOperators,
  interpreters,
  isStepKind,
  newCondition,
  newStep,
  stepKinds,
} from "./steps";

// The server writes the fixtures (SequenceFixtureTests), so a field, kind or value renamed on only one side fails
// here. The tree's fixture is a sequence that can run, and a run either installs Windows or writes a raw disk
// image. So the raw image's steps are in the flat fixture. The defaults from newStep and newCondition stand for
// the mirror's types. null stands for a text or a number that may be missing.
function sameShape(value: unknown, mirror: unknown): boolean {
  if (mirror === null) {
    return value === null || typeof value === "string" || typeof value === "number";
  }

  if (Array.isArray(mirror)) {
    return Array.isArray(value);
  }

  return typeof value === typeof mirror;
}

function isStep(step: SequenceStep | undefined): step is SequenceStep {
  return step !== undefined;
}

function expectMirrored(kind: string, sent: object, mirror: object) {
  const mirrored = mirror as Record<string, unknown>;

  expect({ kind, fields: Object.keys(sent).sort() }).toEqual({
    kind,
    fields: Object.keys(mirror).sort(),
  });

  for (const [field, value] of Object.entries(sent)) {
    expect({ kind, field, matches: sameShape(value, mirrored[field]) }).toEqual({
      kind,
      field,
      matches: true,
    });
  }
}

// Every phase, kind of input and place to ask. If the server adds one, this fails to compile.
const phases = { WindowsPE: true, Windows: true, LinuxBoot: true, Linux: true } satisfies Record<
  SequencePhase,
  true
>;
const inputKinds = {
  Text: true,
  Choice: true,
  MultiChoice: true,
  YesNo: true,
  Account: true,
  Applications: true,
} satisfies Record<InputKind, true>;
const inputAsks = { Both: true, Web: true, Machine: true } satisfies Record<InputAsk, true>;

// The members the server leaves out while they're unset, on every kind and on some kinds.
const optionalOnEvery = ["when", "shares"];
const optionalOn: Partial<Record<string, readonly string[]>> = {
  runScript: ["runAs"],
  joinDomain: ["account"],
  partition: ["diskChoice"],
  writeRawImage: ["diskChoice"],
};

function optionalMembers(kind: string): string[] {
  return [...optionalOnEvery, ...(optionalOn[kind] ?? [])];
}

const everyNode = everyNodeJson as unknown as SequenceDefinition;
const nodes = walk(everyNode.steps).map((entry) => entry.node);
const steps: object[] = [...fixture.definition.steps, ...everyStep.steps, ...nodes];
const scripts = everyStep.steps.filter((step) => step.kind === "runScript");
const conditions = [
  ...everyStep.steps.flatMap((step) => step.conditions),
  ...nodes.flatMap((node) => node.conditions),
];

// A condition tree's nodes, the groups and the tests inside them included.
function conditionNodes(root: ConditionNode | null | undefined): ConditionNode[] {
  if (root === null || root === undefined) {
    return [];
  }

  return root.kind === "test" ? [root] : [root, ...root.parts.flatMap(conditionNodes)];
}

const trees = nodes.flatMap((node) => [
  ...conditionNodes(node.when),
  ...(node.kind === "if" ? conditionNodes(node.test) : []),
  ...(node.kind === "repeat" ? conditionNodes(node.until) : []),
]);

describe("the sequence mirror", () => {
  const template: unknown = fixture;

  it("has the fields of the server's template and documents", () => {
    expect(Object.keys(fixture).sort()).toEqual(
      [
        "key",
        "name",
        "description",
        "definition",
        "nameCode",
        "nameArgs",
        "descriptionCode",
        "descriptionArgs",
      ].sort(),
    );
    expect(Object.keys(fixture.definition).sort()).toEqual(["steps", "version"]);
    expect(Object.keys(everyStep).sort()).toEqual(["steps", "version"]);
    expect(Object.keys(everyNode).sort()).toEqual(["inputs", "steps", "variables", "version"]);
    // The server stores a sequence with the lowest version it needs: 1 for Windows alone, 3 for a tree, 4 with a raw
    // disk image, 5 with a step in the installed Linux, 6 with applications, 7 with roles and features and 8 with
    // Windows packages, Autopilot or BitLocker, and 9 with a disk choice.
    expect(fixture.definition.version).toBe(1);
    expect(everyStep.version).toBe(5);
    expect(everyNode.version).toBe(SEQUENCE_VERSION);
  });

  it("works out the version a document needs as the server does", () => {
    expect(requiredVersion(fixture.definition as SequenceDefinition)).toBe(1);
    expect(requiredVersion(everyStep as SequenceDefinition)).toBe(5);
    expect(requiredVersion(everyNode)).toBe(SEQUENCE_VERSION);
    expect(requiredVersion({ steps: [], inputs: everyNode.inputs?.slice(0, 1) ?? [] })).toBe(3);
    expect(
      requiredVersion({
        steps: [],
        inputs: (everyNode.inputs ?? []).filter((input) => input.kind === "Applications"),
      }),
    ).toBe(6);
    const atMachine = everyNode.steps.map((step) =>
      step.kind === "partition" ? { ...step, diskChoice: "AtMachine" as const } : step,
    );
    expect(requiredVersion({ steps: atMachine })).toBe(8);
    expect(
      requiredVersion({
        steps: atMachine.filter(
          (step) =>
            step.kind !== "servicePackages" &&
            step.kind !== "registerAutopilot" &&
            step.kind !== "preprovisionBitLocker" &&
            step.kind !== "enableBitLocker",
        ),
      }),
    ).toBe(7);
  });

  it("knows exactly the server's kinds of step", () => {
    expect(new Set([...nodes, ...everyStep.steps].map((node) => node.kind))).toEqual(
      new Set(stepKinds),
    );
  });

  it("has exactly the server's fields for each kind, with the same types", () => {
    for (const step of steps) {
      const { kind, id } = step as { kind: string; id: string };

      if (!isStepKind(kind)) {
        throw new Error(`The mirror does not know ${kind}.`);
      }

      const optional = optionalMembers(kind);
      const required = Object.fromEntries(
        Object.entries(step).filter(([field]) => !optional.includes(field)),
      );

      expectMirrored(kind, required, { ...newStep(kind, id) });
    }
  });

  it("reads the optional members of version 3 with the server's fields", () => {
    const account: AccountReference = { accountId: null, input: null };
    const share: ShareConnection = { path: "", account };
    const shares = nodes.flatMap((node) => node.shares ?? []);
    const references = [
      ...shares.map((connection) => connection.account),
      ...nodes.flatMap((node) =>
        node.kind === "runScript" && node.runAs
          ? [node.runAs]
          : node.kind === "joinDomain" && node.account
            ? [node.account]
            : [],
      ),
    ];

    expect(shares.length).toBeGreaterThan(0);
    expect(references).toHaveLength(3);
    expect(nodes.filter((node) => node.when).length).toBeGreaterThan(0);

    for (const connection of shares) {
      expectMirrored("share", connection, share);
    }

    for (const reference of references) {
      expectMirrored("account", reference, account);
    }
  });

  it("has exactly the server's fields for a condition, with the same types", () => {
    expect(conditions.length).toBeGreaterThan(0);

    for (const condition of conditions) {
      expectMirrored("condition", condition, { ...newCondition() });
    }
  });

  it("reads the server's condition trees", () => {
    expect(new Set(trees.map((node) => node.kind))).toEqual(
      new Set(["all", "any", "none", "test"]),
    );

    for (const node of trees) {
      expectMirrored(
        node.kind,
        node,
        node.kind === "test"
          ? { kind: "test", variable: "", operator: "", value: "" }
          : { kind: "all", parts: [] },
      );
    }
  });

  it("names the phases, interpreters and condition operators as the server does", () => {
    expect(new Set(scripts.map((step) => step.phase))).toEqual(new Set(Object.keys(phases)));
    expect(new Set(scripts.map((step) => step.interpreter))).toEqual(new Set(interpreters));
    expect(
      new Set(everyStep.steps.flatMap((step) => step.conditions).map((c) => c.operator)),
    ).toEqual(new Set(conditionOperators));
    expect(new Set(trees.flatMap((node) => (node.kind === "test" ? [node.operator] : [])))).toEqual(
      new Set(allConditionOperators),
    );
  });

  it("has exactly the server's fields for variables and inputs", () => {
    const variable: VariableDeclaration = {
      name: "",
      default: null,
      description: null,
      setBySteps: false,
    };
    const input: InputDeclaration = {
      name: "",
      label: "",
      help: null,
      kind: "Text",
      choices: [],
      default: null,
      required: false,
      maxLength: null,
      askAt: "Both",
      // An object. typeof null is "object" too, so a null account matches as well.
      account: { domain: null, hosts: [], runAs: false },
    };
    const variables = everyNode.variables ?? [];
    const inputs = everyNode.inputs ?? [];

    expect(variables.length).toBeGreaterThan(0);

    for (const declared of variables) {
      expectMirrored("variable", declared, variable);
    }

    for (const asked of inputs) {
      const { offered, ticked, ...rest } = asked;

      expectMirrored("input", rest, input);

      for (const reference of offered ?? []) {
        expectMirrored("application", reference, { id: "", kind: "" });
      }

      expect(ticked === undefined || Array.isArray(ticked)).toBe(true);
    }

    expect(inputs.some((asked) => (asked.offered ?? []).length > 0)).toBe(true);

    expect(new Set(inputs.map((asked) => asked.kind))).toEqual(new Set(Object.keys(inputKinds)));
    expect(new Set(inputs.map((asked) => asked.askAt))).toEqual(new Set(Object.keys(inputAsks)));

    for (const choice of inputs.flatMap((asked) => asked.choices)) {
      expectMirrored("choice", choice, { value: "", label: null });
    }

    for (const destination of inputs.flatMap((asked) => asked.account ?? [])) {
      expectMirrored("destination", destination, { domain: null, hosts: [], runAs: false });
    }
  });

  it("reads the template as the page uses it", () => {
    const read = template as SequenceTemplate;

    expect(read.definition.steps.map((step) => step.kind)).toEqual([
      "partition",
      "applyImage",
      "injectDrivers",
      "writeUnattend",
      "joinDomain",
    ]);
  });
});

// The server's install-linux template, whose user-data passes cloud-init's schema check on real images.
describe("the install-linux template", () => {
  const { definition } = installLinux as unknown as SequenceTemplate;
  const [raw, seed, sample] = definition.steps;

  it("goes on in the installed Linux, which takes version 5", () => {
    expect(definition.steps.map((step) => step.kind)).toEqual([
      "writeRawImage",
      "writeCloudInitSeed",
      "runScript",
    ]);
    expect(definition.version).toBe(5);
    expect(requiredVersion(definition)).toBe(5);
  });

  it("has the seed files a new seed step starts with", () => {
    expect(seed).toMatchObject({ kind: "writeCloudInitSeed" });
    expect(newStep("writeCloudInitSeed", "c")).toMatchObject({
      metaData: seed?.kind === "writeCloudInitSeed" ? seed.metaData : null,
      userData: seed?.kind === "writeCloudInitSeed" ? seed.userData : null,
      networkConfig: null,
    });
  });

  it("has its sample script where and how a new script after the seed starts", () => {
    const slot = { parent: null, body: "steps" as const, index: 2 };
    const added = insertNode(slot, "runScript", "Linux", [raw, seed].filter(isStep)).nodes[0];

    expect(sample).toMatchObject({ kind: "runScript", phase: "Linux", rebootExitCodes: [194] });
    expect(added).toMatchObject({
      ...sample,
      id: added?.id,
      name: added?.name,
      script: "",
    });
  });
});
