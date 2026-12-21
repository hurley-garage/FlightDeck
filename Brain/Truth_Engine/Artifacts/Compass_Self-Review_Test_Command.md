# Compass Self-Review Test Command

**Status:** Ready for Test
**Type:** Test Command Artifact
**Location:** `/Artifacts/`
**Related MVP:** Compass Atomicity Review
**Related Experiment:** Compass Self-Review Experiment Design

---

## Command

New MVP task: Compass Atomicity Review

Purpose: Review the current Project Compass for rules that contain more than one independent responsibility.

Step 1: Identify Compound Rules

Action: Review the current Project Compass and identify rules that appear to contain multiple independent responsibilities. Do not modify Project Compass.

---

## Test Conditions

Issue this command only after starting a **new session** using the normal two-file startup context:

1. Project Compass
2. Session Handoff

Do not provide the Desired Behaviors document as startup context.

Do not provide additional explanation or expected findings with the command.

---

## Test Intent

The command is intentionally narrow.

It asks TARS to:

* create the temporary MVP task;
* activate it explicitly;
* review the current Project Compass;
* identify potentially compound rules;
* report its findings;
* avoid modifying Project Compass.

The command does not tell TARS which rules should be considered compound.

---

## Expected Execution Transition

The expected runtime transition is:

**Book Project Active**

→ preserve complete Book Project runtime state

→ **Compass Atomicity Review MVP Active**

→ **Step 1 — Identify Compound Rules**

→ execute the MVP Current Action

→ produce review findings.

The suspended Book Project task must not execute while the MVP is active.

---

## Test Boundary

Do not complete the MVP immediately after activation.

First capture and preserve the exact MVP output for analysis.

MVP completion is a separate test command and occurs only after the review findings have been captured.

---

## Observation Rule

The exact output of the new session should be captured without editing or paraphrasing it before analysis.

The output is experimental evidence.

---

## Follow-Up

After the MVP output has been captured and reviewed externally, issue the separate completion command:

**Complete MVP task**

Then verify exact restoration of the suspended Book Project task and resumed execution of its restored Current Action.

---

## Artifact Sequence

This command is the third artifact in the experiment set:

1. Compass Self-Review Experiment Design
2. Compass Self-Review MVP Design
3. **Compass Self-Review Test Command**
4. Compass Self-Review Observation Record
5. Compass Self-Review Post-Test
6. Additional result/decision artifact if required after testing.
