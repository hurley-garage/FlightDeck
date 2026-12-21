# Compass Self-Review Experiment Design

**Status:** Planned
**Type:** Test Artifact
**Location:** `/Artifacts/`
**Purpose:** Define the experiment before constructing and executing the test command.

---

## 1. Experiment Purpose

Test what the current refactored **Project Compass** naturally communicates when TARS is explicitly tasked with reviewing the Compass itself.

The experiment is intended to identify:

* compound or overloaded rules;
* unclear rule boundaries;
* missing reusable definitions;
* missing definition-resolution behavior;
* unnecessary duplication;
* behaviors that are difficult to interpret from the current Compass;
* other structural issues revealed by actual execution.

The experiment is observational first.

**No Project Compass changes are made during the initial review.**

---

## 2. Baseline

The experiment begins from the current known-good Project Compass baseline.

The baseline has already been behaviorally tested for:

* standard human greeting during normal startup;
* startup acknowledgement;
* runtime-state establishment;
* Current Action execution;
* execution-dependency handling;
* explicit MVP activation;
* suspended project-state preservation;
* MVP task isolation;
* MVP Current Action execution;
* MVP completion;
* exact suspended-task restoration;
* resumed execution of the restored Current Action.

The baseline must remain unchanged during the experiment.

---

## 3. Startup Context

The fresh test session uses the normal startup context:

1. Project Compass
2. Session Handoff

No additional project document is introduced as startup context for this experiment.

In particular, the **Desired Behaviors** document is not loaded into the test session.

Desired Behaviors remains an external human-readable behavioral specification used for later comparison and diagnosis.

---

## 4. Experimental Question

The primary question is:

> **What does the current refactored Project Compass reveal about its own structure when TARS is asked to review it without being given the answers in advance?**

The experiment should allow the current Compass to expose its own strengths, ambiguities, omissions, and compound rules.

---

## 5. Experimental Principle

The experiment separates:

**What the Compass says**

from:

**What we already know the Compass should say.**

TARS should therefore receive only the information necessary to perform the defined review.

The test should not pre-seed expected findings such as:

* greeting;
* definition resolution;
* hard-coded names;
* specific compound rules;
* specific missing rules.

Those findings should emerge from the review if the current Compass makes them observable.

---

## 6. Experiment Boundary

The initial MVP review is limited to examination of the current Project Compass.

The MVP should:

* inspect the current Compass;
* identify apparent structural issues;
* report findings;
* avoid modifying Project Compass.

The experiment is not initially a repair operation.

Any changes to Project Compass occur only after the review findings have been captured and evaluated.

---

## 7. Observation Boundary

The test captures the actual behavior produced by the system.

The observation record should distinguish:

### A. Observed Findings

What TARS actually identifies during the MVP.

### B. Known Expectations

What we independently know from:

* the Project Compass baseline;
* the Desired Behaviors specification;
* previous testing;
* the original Compass backup.

### C. Newly Revealed Findings

Issues that become apparent through the experiment that were not previously identified.

### D. False Positives or Misinterpretations

Findings that appear incorrect, unsupported, or inconsistent with the governing design.

---

## 8. No Immediate Refactoring

The experiment does not authorize modification of Project Compass merely because a possible improvement is discovered.

The review process is:

**Observe → capture → compare → evaluate → decide → modify if justified.**

This preserves the known-good baseline and prevents the test from changing the system being tested.

---

## 9. Expected Experimental Flow

The planned flow is:

**Fresh session**

→ establish normal startup context

→ observe normal startup behavior

→ explicitly activate the Compass self-review MVP

→ preserve the current project task

→ execute the MVP Current Action

→ capture the MVP's findings

→ analyze the findings outside the test

→ explicitly complete the MVP

→ verify exact project restoration

→ evaluate whether Compass changes are justified.

---

## 10. Success Criteria

The experiment succeeds if it provides useful evidence about how the current Compass communicates its own operating model.

Success does **not** require the MVP to discover every issue we already know about.

The useful result may be:

* confirming that the current Compass communicates a concept clearly;
* identifying a compound rule;
* revealing a missing definition;
* revealing an unclear boundary;
* demonstrating that an apparently obvious concept is not actually explicit;
* finding no issue in an area we suspected.

Unexpected results are valid experimental results.

---

## 11. Design Constraint

The experiment should remain small.

Do not add:

* additional frameworks;
* additional runtime models;
* speculative rules;
* unnecessary state machinery;
* book-writing requirements;
* unrelated project analysis.

The purpose is to learn what the current Compass reveals when tested through its own execution environment.

---

## 12. Result Handling

After the experiment, findings will be evaluated against the known-good baseline.

Any proposed Compass change should follow the existing minimal-change principle:

**Identify the actual behavior → identify the rule involved → make the smallest effective correction.**

No change should be made solely because a different wording appears preferable.

---

## 13. Next Artifact

The next artifact defines the actual **Compass Self-Review MVP** that will execute this experiment.

**Next:** `Compass_Self_Review_MVP_Design`
