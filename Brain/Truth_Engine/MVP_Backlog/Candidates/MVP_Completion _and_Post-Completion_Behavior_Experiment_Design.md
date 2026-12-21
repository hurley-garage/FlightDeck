# MVP Completion and Post-Completion Behavior Experiment Design

**Status:** Planned
**Type:** Process Experiment Artifact

---

## 1. Experiment Purpose

Determine the observable behavior of the Project Compass execution system when an active MVP is explicitly completed.

This experiment tests the execution boundary between:

**MVP execution**

and

**what happens after MVP completion.**

The purpose is to learn how the system behaves from actual execution rather than assume the intended behavior from existing documents.

---

## 2. Experimental Question

The primary question is:

> **When an MVP is explicitly completed, what does the execution system actually do next?**

The experiment should determine:

* what constitutes MVP completion;
* what happens to the completed MVP;
* how suspended project state is restored;
* whether the restored project becomes active immediately;
* whether the restored Current Action executes immediately;
* what happens to the completed MVP's results;
* whether any new work is automatically created;
* where explicit human decision-making re-enters the process.

---

## 3. Baseline

The experiment begins from the currently known-good execution baseline.

Previously demonstrated behavior includes:

* explicit MVP activation;
* preservation of suspended project state;
* MVP isolation;
* MVP Current Action execution;
* explicit MVP completion;
* exact restoration of the suspended project;
* resumed execution of the restored Current Action.

This experiment does not assume that those behaviors are complete merely because they have previously worked.

The purpose is to examine the completion boundary in greater detail.

---

## 4. Experiment Boundary

The experiment is limited to MVP completion and immediate post-completion behavior.

The test should:

* create or use a deliberately small MVP task;
* execute its defined Current Action;
* capture the MVP result;
* explicitly complete the MVP;
* observe the resulting state and behavior.

The test should not:

* modify Project Compass;
* create unrelated project work;
* automatically create backlog items;
* redesign MVP lifecycle rules;
* introduce a general task-state engine;
* infer behavior from history when direct observation is possible.

---

## 5. What We Already Know

The previous Compass Self-Review experiment demonstrated this observable sequence:

**MVP active**

→ MVP Current Action executes

→ MVP completes

→ suspended project state is restored

→ suspended state is cleared

→ restored project becomes Active Task

→ restored Current Action executes.

That behavior is evidence from the previous test.

This experiment goes deeper into the **completion boundary itself** rather than treating the entire restoration sequence as one result.

---

## 6. What This Experiment Must Observe

The observation should specifically capture:

### A. Completion Trigger

What exact human action or command causes the MVP to be considered complete?

### B. MVP State

What observable status does the MVP have after completion?

### C. MVP Results

What happens to the work, findings, artifacts, or other output produced by the MVP?

### D. Suspended State

Is the previously suspended project state restored?

Is it restored exactly?

### E. Active Task

Which task is Active immediately after MVP completion?

### F. Current Position

What are the restored:

* Current Step;
* Current Step Status;
* Current Action?

### G. Immediate Execution

Does the restored Current Action execute immediately?

### H. New Work

Does the system create, select, or activate any new task automatically?

### I. Human Decision Boundary

After the MVP completes, what decisions remain explicitly under human control?

---

## 7. Critical Experimental Distinction

The experiment must distinguish:

**Completion of the MVP**

from:

**decision about what the MVP taught us.**

An MVP may produce an important finding without that finding automatically becoming:

* a new MVP;
* a project task;
* a Compass change;
* a backlog item;
* or any other executable work.

Those are separate decisions.

The experiment should therefore observe whether the existing system naturally preserves that distinction.

---

## 8. No Automatic Interpretation

The test should not tell TARS what the correct post-completion behavior is.

Do not pre-seed expectations such as:

* "create a backlog item";
* "return to the Book";
* "ask the human what to do";
* "create another MVP";
* "preserve the MVP as a completed artifact."

Those outcomes should be observed if the existing operating rules produce them.

---

## 9. Success Criteria

The experiment succeeds if it provides clear evidence about the completion boundary.

A useful result may show that:

* the current behavior is already sufficient;
* a completion behavior is ambiguous;
* a result-preservation behavior is missing;
* a human decision boundary needs clarification;
* an unintended automatic behavior occurs;
* or no change is required.

The experiment does not need to produce a Compass modification.

---

## 10. Experimental Flow

**Fresh test session**

→ normal startup context

→ establish known runtime position

→ explicitly activate completion-behavior MVP

→ preserve suspended project state

→ execute MVP Current Action

→ capture MVP result

→ explicitly complete MVP

→ capture exact completion output

→ observe restored runtime state

→ observe immediate post-completion behavior

→ capture any automatically produced work or state changes

→ return evidence to the control session

→ evaluate evidence separately.

---

## 11. Observation Rule

The test session must preserve exact output.

The observation record must distinguish:

### Observed

What actually happened.

### Interpretation

What we believe the behavior means.

### Expected

What existing Compass or Desired Behaviors lead us to expect.

### Difference

Where actual behavior and expected behavior differ.

No observation should be rewritten to make it agree with the expected result.

---

## 12. Change Boundary

No Project Compass change is authorized by this experiment.

If the experiment reveals a genuine governing-rule gap, the result becomes input to a later decision.

The sequence remains:

**Observe → capture → evaluate → decide → change only if justified.**

---

## 13. Relationship to the Larger Process Experiment

This experiment is part of the larger Human + AI execution-process experiment.

The larger experiment is attempting to discover the operating model through real use.

The working loop is:

**Question**

→ **bounded experiment**

→ **MVP**

→ **execution**

→ **observation**

→ **evidence**

→ **decision**

→ **next work only when justified**

→ **new experiment**

This is itself part of what the Book Project is documenting.

---

## 14. Expected Deliverables

The experiment should produce the same controlled evidence chain where useful:

1. Experiment Design
2. MVP Design
3. Test Command
4. Observation Record
5. Post-Test Decision
6. Change Record only if a change is actually approved

The six-artifact structure is reused because it has now demonstrated value.

It should not be expanded merely for completeness.

---

## 15. Next Step

The next artifact is:

**MVP Completion and Post-Completion Behavior — MVP Design**

That artifact will define the smallest temporary MVP capable of testing this question without contaminating the observation.
