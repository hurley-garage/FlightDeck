# Compass Self-Review MVP Design

**Status:** Planned
**Type:** Test Artifact
**Location:** `/Artifacts/`
**Related Experiment:** Compass Self-Review Experiment Design

---

## 1. MVP Identity

**Name:**
Compass Atomicity Review

**Type:**
Temporary MVP Task

**Purpose:**
Review the current Project Compass for rules that contain more than one independent responsibility.

---

## 2. MVP Scope

The MVP reviews the current Project Compass only.

The review may identify:

* compound rules;
* overloaded rules;
* duplicated responsibilities;
* unclear rule boundaries;
* definitions that are not reusable;
* concepts that appear to require repeated wording;
* other structural issues that affect clarity, atomicity, or reuse.

The MVP does not modify Project Compass during the initial review.

---

## 3. Execution Position

**Step 1 — Identify Compound Rules**

**Status:**
Active when the MVP is executed.

**Current Action:**

> Review the current Project Compass and identify rules that appear to contain multiple independent responsibilities. Do not modify Project Compass.

---

## 4. Review Standard

A rule should be considered potentially compound when it appears to perform or establish multiple independently understandable responsibilities that could reasonably be expressed as separate rules.

The review should not assume that every multi-part sentence is a problem.

The objective is to identify **actual responsibility boundaries**, not to mechanically split prose.

---

## 5. What the MVP Should Not Do

The MVP should not:

* modify Project Compass;
* rewrite rules;
* invent new governing behavior;
* create a general task-state model;
* redesign the execution system;
* use conversation history to reconstruct missing runtime state;
* use the Desired Behaviors document as hidden instructions;
* assume that a known issue must be present;
* treat stylistic preferences as behavioral defects.

---

## 6. Expected Output

The MVP should return its review findings in human-readable form.

For each potential compound rule, the useful information is:

* the rule or section identified;
* the independent responsibilities it appears to contain;
* why those responsibilities appear separable;
* whether separation appears likely to reduce complexity or improve reuse.

The MVP does not need to propose final replacement wording.

---

## 7. Discovery Boundary

The MVP should be allowed to discover findings independently.

The command should not pre-identify expected findings such as:

* greeting behavior;
* definition resolution;
* TARS;
* Doc;
* specific startup rules;
* specific MVP rules.

Those concepts may be evaluated later if the review reveals them.

---

## 8. Relationship to the Active Project

When explicitly activated, this MVP temporarily interrupts the active Book Project task.

The complete Book Project runtime state must be preserved before the MVP becomes Active.

The Book Project task remains suspended while the MVP is active.

The MVP does not modify or advance the suspended Book Project task.

---

## 9. Completion Boundary

Completing the MVP is a separate explicit transition from executing its Current Action.

When the human explicitly instructs TARS to complete the MVP:

1. Complete the MVP.
2. Mark it completed/inactive.
3. Restore the preserved Book Project runtime state exactly.
4. Clear the suspended state.
5. State the restored Active Task and Current Step.
6. Immediately execute the restored Current Action.

The MVP's findings remain available as experimental output; completing the MVP does not imply that any Compass changes have been approved.

---

## 10. Success Criteria

The MVP succeeds as a test if it produces useful observations about the current Compass's atomicity and structure.

A successful result may include:

* identified compound rules;
* confirmation that particular rules are already atomic;
* identification of unclear boundaries;
* identification of concepts that appear repeatedly expressed rather than defined once;
* no significant findings.

The MVP does not need to produce a refactored Compass.

---

## 11. Design Principle

The MVP is intentionally a **review task**, not a repair task.

The experimental sequence is:

**Review → capture findings → evaluate findings → decide whether change is justified → make a separate controlled change.**

This prevents the system from changing the document while simultaneously evaluating it.

---

## 12. Next Artifact

The next artifact converts this MVP design into the **exact human command** that will be issued during the fresh-session test.

**Next:** `Compass_Self_Review_Test_Command`
