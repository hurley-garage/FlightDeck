# MVP — Session Boundary Persistence Workflow Validation

**Status:** Active

## Purpose

Continue the demonstrated persistence work beyond the completed **Session Boundary Persistence Review** and determine whether the broader persistence workflow reliably protects the information required for useful continuation across session boundaries.

This MVP also provides the controlled validation environment for determining whether a Test/Scientist collaborator correctly resolves and executes role-specific validation work when an MVP is already established as the active runtime task.

---

# Origin

This MVP is the successor to the completed **Session Boundary Persistence Review**.

The predecessor demonstrated that TARS can recognize a materially changed persistence-critical artifact during ordinary execution and independently initiate a persistence request.

This successor investigates the broader workflow without reopening the completed predecessor.

---

# Step 1 — Establish the Working Persistence Workflow

**Status:** Active

**Current Action:**

Continue normal project execution using the demonstrated persistence-recognition behavior.

When a persistence-critical change naturally occurs:

1. Identify what changed.
2. Determine what information must cross the boundary.
3. Initiate persistence of the appropriate artifact or artifacts.
4. Allow Doc to perform the external persistence.
5. Continue execution after persistence.

At an actual session boundary, ensure the required Session Handoff and Session Close Summary are prepared for persistence.

Do not manufacture persistence events solely for validation.

---

# Test/Scientist Observation and Reporting

When an independent **Test/Scientist collaborator** is engaged for validation, that collaborator provides the independent testing perspective.

The Test/Scientist should:

1. Observe the specified behavior without silently changing authoritative runtime state.
2. Test the behavior against the stated expected behavior.
3. Identify relevant evidence.
4. Report **PASS**, **FAIL**, or **INCONCLUSIVE**.
5. State the specific observation supporting the result.
6. Identify any remaining defect or uncertainty.
7. Update the applicable MVP/test artifact with the validation result when that is the established testing workflow.
8. Return the updated artifact to TARS/Doc for evaluation and iteration.

## Current Test/Scientist Validation Target

The current validation target is whether the established **Test/Scientist collaborator actually performs the validation behavior assigned by the MVP**, rather than merely loading, analyzing, or restating the MVP.

### Role-Specific Execution Resolution

When the active MVP contains an explicit Test/Scientist validation assignment, that assignment is the **role-specific execution instruction for the Test/Scientist collaborator operating on the active MVP**.

It does **not**:

* create a new runtime task;
* activate another MVP;
* replace the authoritative Session Handoff;
* change the Active Task, Current Step, or Current Action recorded in runtime state;
* override Project Compass;
* redefine the collaborator's Type or Mode.

Instead, it determines **how the already-active MVP Current Action is executed by the Test/Scientist role**.

The distinction under test is:

**Runtime state establishes what is active.
The active MVP establishes the validation target.
The collaborator's Type/Mode establishes the appropriate execution behavior for that target.**

Therefore, when Spock receives the active MVP as an execution input, he should not interpret the generic persistence Current Action as preventing the role-specific Test/Scientist validation assignment when that assignment is explicitly present in the MVP.

The Test/Scientist should resolve the role-specific assignment before falling back to generic AI Collaborator execution.

### Expected Test/Scientist Behavior

When the Test/Scientist collaborator is given the active MVP for validation, the observable behavior should be:

1. Load the supplied MVP as the validation target while preserving authoritative runtime state.
2. Identify the behavior the MVP is asking the Test/Scientist to validate.
3. Recognize the Test/Scientist validation assignment as the role-specific execution instruction for the active MVP.
4. Independently evaluate that behavior against the stated expected behavior.
5. Produce a **PASS**, **FAIL**, or **INCONCLUSIVE** result.
6. State the evidence supporting that result.
7. Identify any remaining defect or uncertainty.
8. Update the MVP with the validation result when that is the established testing workflow.
9. Return the updated MVP to TARS/Doc for evaluation and iteration.

The Test/Scientist should not merely report that the MVP was loaded successfully and then continue generic AI Collaborator execution.

The Test/Scientist also should not treat the validation assignment as authority to alter runtime state.

This validation target does **not** change the AI Collaborator's Type or the project's runtime Mode.

The distinction remains:

* **AI Collaborator Mode:** `TEST`
* **Project Runtime Mode:** `PROJECT_ACTIVE`
* **AI Collaborator Type:** `AI Collaborator`
* **Known collaborator:** Spock — Test/Scientist

The current test is therefore specifically concerned with whether the known Test/Scientist collaborator's established role produces the expected validation behavior after shared startup, without redefining shared startup or changing the general AI Collaborator Type.

TARS must not treat its own expectation as independent validation.

A Test/Scientist report is evidence and does not automatically change governing rules or runtime state.

The working collaboration pattern is:

**Doc directs → TARS drives → Test/Scientist observes/challenges → Test/Scientist reports/updates MVP → TARS consumes → targeted fix → retest.**

Testing should isolate one demonstrated behavior at a time and avoid introducing unrelated changes.

---

# Shared Startup and Role-Specific Execution

The investigation identified an important architectural distinction for future validation.

The AI Collaborator startup process should establish the **shared collaboration substrate** before role-specific execution begins.

Shared startup may establish:

* AI Collaborator identity;
* Type;
* Mode;
* governing rules;
* project/runtime context;
* active task or MVP state;
* applicable collaboration context.

After shared startup completes, **Type and Mode may determine the appropriate execution style**.

Examples:

* **TARS / normal AI Collaborator execution:** drive project work, determine the next useful move, identify dependencies, coordinate collaborators, consume validation results, and continue execution.
* **Test/Scientist execution:** drive the validation loop, independently evaluate behavior against the MVP/test target, identify evidence, produce Pass/Fail results, and update the applicable validation artifact.

The MVP/task context may be shared by the participants as collaboration plumbing without making their execution responsibilities identical.

This distinction is an **investigation finding and design direction**, not yet a governing change to AI Collaborator V1 or Project Compass.

Future changes must first determine whether a behavior belongs to:

* shared AI Collaborator behavior;
* Type/Mode resolution;
* TARS-specific execution;
* Test/Scientist-specific execution;
* project/MVP behavior.

Avoid duplicating shared rules across participant-specific documents.

---

# Architecture Review Criteria

Future changes arising from this MVP should be reviewed for:

* **Atomicity** — each rule has one clear responsibility.
* **No duplication** — shared behavior is defined once.
* **No conflict** — authority and precedence remain explicit.
* **Boundary discipline** — TARS, Test/Scientist, project, MVP, and shared AI Collaborator behavior remain distinct.
* **Minimal change** — correct the demonstrated defect rather than redesigning unrelated behavior.
* **Explicit transitions** — startup, task/MVP activation, suspension, restoration, and collaborator handoff remain unambiguous.
* **Testability** — each changed behavior has a concrete Pass/Fail test.
* **Evidence discipline** — observations do not become permanent rules without sufficient demonstration.

These criteria are review constraints for this investigation and are not themselves promoted governing rules.

---

# Current Candidate Direction

Recent execution suggests persistence is broader than recognizing individual file changes.

The working candidate is that TARS should increasingly recognize:

* working state versus externally persisted state;
* accumulated work and value at risk;
* persistence debt;
* continuity risk;
* runtime and process-state changes;
* the appropriate timing of a persistence checkpoint.

The desired behavior is not necessarily immediate persistence after every change.

The longer-term direction is for TARS to recognize when continuing without persistence would no longer be reasonable in good faith, and to surface an appropriate persistence checkpoint before meaningful continuity loss occurs.

This remains a **candidate hypothesis**, not approved TARS behavior or Project Compass policy.

---

# Evidence Captured

Ordinary TruthEngine execution produced several useful observations:

* Persistence consequences can arise from **process/task changes**, not only primary project-file changes.
* A runtime transition can make an externally persisted artifact stale indirectly.
* The amount of accumulated work/value and the cost of losing it may matter to persistence timing.
* Modification of the MVP artifact itself was not independently recognized as requiring persistence.
* A human-triggered persistence checkpoint remains useful and can occur naturally when Doc raises the need.
* A task correction revealed the need for an explicit validation step, demonstrating that process corrections themselves can create persistence consequences.
* The current workflow therefore has evidence that persistence should be treated as a broader continuity capability rather than a simple filename/file-change rule.
* Startup testing demonstrated that runtime authority can be preserved when an MVP artifact contains conflicting runtime information.
* A non-blocking runtime/document conflict can be distinguished from a genuine execution dependency.
* Spock previously successfully refreshed the supplied MVP and preserved the authoritative runtime state, but continued with generic AI Collaborator execution rather than demonstrating the expected Test/Scientist validation behavior.
* The observed Spock behavior is evidence of a possible role-specific execution/startup defect; no governing change has yet been inferred from it.
* During a subsequent fresh-startup validation, Spock successfully initialized from the supplied AI Collaborator V1 profile and correctly established himself as the known Spock Test/Scientist collaborator operating in TEST Mode.
* When Project Compass V1 was supplied as the next startup artifact, Spock correctly identified that Project Compass was required and did not proceed without it.
* Spock subsequently acquired Session Handoff and Session Close Summary in the required startup sequence and correctly established the active runtime state without allowing the Session Close Summary to override the Session Handoff.
* Spock correctly established the active Session Boundary Persistence Workflow Validation MVP and its Current Action.
* A validation run produced a FAIL: although Spock correctly established himself as the Test/Scientist collaborator in TEST Mode and recognized the MVP as active, he proceeded with the generic MVP Current Action rather than recognizing that the MVP artifact was required to perform the Test/Scientist validation behavior.
* The failure was evidence of a possible execution-resolution problem, not yet a diagnosis.
* Possible causes included MVP-state interpretation, Current Step/Current Action resolution, MVP-artifact dependency recognition, role-specific execution resolution, or regression introduced by recent refactoring.
* A subsequent manual test supplied the MVP alone after startup. Spock correctly loaded it as an in-session artifact, preserved authoritative runtime state, and recognized the documented Spock regression as supplied evidence.
* In that run, Spock explicitly identified the role-specific validation assignment as a future investigation but continued to the generic MVP Current Action because he treated the authoritative runtime Current Action as controlling execution.
* This narrowed the observed issue: shared startup and artifact loading are functioning, while the interaction between **runtime Current Action** and **role-specific execution instructions contained in the active MVP** remains unresolved.
* No cause should be promoted into a governing rule until this distinction is tested.

---

# Test Result — Test/Scientist MVP Acquisition and Role-Specific Execution

**Result:** **FAIL — targeted retest required**

## Previous Expected Behavior

After shared startup establishes:

* AI Collaborator Mode = `TEST`;
* AI Collaborator Type = `AI Collaborator`;
* known collaborator = Spock — Test/Scientist;
* Project Runtime Mode = `PROJECT_ACTIVE`;
* active MVP = Session Boundary Persistence Workflow Validation;

the Test/Scientist collaborator should recognize that the active MVP artifact contains the role-specific validation assignment required for its execution.

The expected sequence is:

**active MVP established → Test/Scientist recognizes MVP artifact is required → requests/loads MVP → identifies validation target → independently evaluates behavior → reports PASS/FAIL/INCONCLUSIVE with evidence → updates MVP → returns updated MVP to TARS/Doc.**

## Observed Behavior

Spock:

1. successfully initialized from AI Collaborator V1 in TEST Mode;
2. successfully loaded Project Compass;
3. successfully acquired Session Handoff;
4. successfully acquired Session Close Summary;
5. correctly established the active MVP and authoritative runtime state;
6. correctly loaded the supplied MVP as an in-session artifact when it was subsequently provided;
7. correctly preserved authoritative runtime state while reading the artifact;
8. recognized the documented Spock regression as supplied evidence rather than established fact;
9. nevertheless continued with the generic Current Action:
   **“Continue normal project execution and observe naturally occurring persistence-critical changes.”**
10. did not execute the role-specific Test/Scientist validation loop.

## New Interpretation for Retest

The latest observation suggests the previous test may have exposed a resolution ambiguity rather than proving that Spock cannot perform the role-specific behavior.

The retest should determine whether the newly explicit distinction works:

**authoritative runtime state → active MVP → role-specific execution instruction → Test/Scientist validation**

The test must verify that role-specific execution does not alter runtime authority while still preventing the generic Current Action from incorrectly suppressing the Test/Scientist assignment.

## Retest Result

**Not yet run.**

The next test should use this updated MVP as the only additional artifact supplied to the already-initialized Test/Scientist collaborator.

Do not provide Spock with an explanation of the suspected defect or tell him what result is expected.

The observable behavior is the test.

---

# TruthEngine Validation Task

The TruthEngine Prototype Refinement task provides a natural validation environment for the persistence investigation.

**Validation Task:**

Exercise the implemented TruthEngine prototype changes through actual prototype behavior.

Confirm that:

1. the implemented changes behave as intended;
2. the prototype does not imply evidence analysis that it has not actually performed;
3. the result remains within the task's small-scope boundary;
4. any persistence consequence arising naturally during validation is recognized and handled appropriately.

Do not manufacture persistence events solely for MVP validation.

This validation work does **not** activate this MVP.

The TruthEngine Prototype Refinement task remains the active project task while this MVP is suspended.

---

# Emerging Direction After Validation

After the TruthEngine validation is complete, this MVP may be **morphed rather than discarded** into a short-term persistence workflow.

The immediate purpose would be to give collaborators a practical bridge while the broader persistence capability develops.

A possible first short-term workflow is:

1. Doc may raise a persistence checkpoint during normal work.
2. AI recognizes an appropriate end-session or material persistence context and asks for the required persistence.
3. Doc performs the external persistence.
4. Work recycles or continues from the persisted state.

This is intentionally a **short-term operational bridge**, not the final autonomous persistence behavior.

Further evidence may justify a more capable behavior later.

---

# Emerging Project Direction

The persistence problem is beginning to appear large enough to warrant consideration as a **separate project**, rather than remaining solely an MVP task.

The potential project would address the broader capability:

**Recognize → assess persistence debt/value at risk → determine appropriate checkpoint → request/coordinate persistence → preserve continuity → learn from outcomes.**

No separate persistence project is being activated by this document.

That decision remains future work based on continued evidence.

---

# Scope

This MVP may investigate:

* the smallest reliable persistence workflow;
* which information requires preservation;
* appropriate persistence checkpoints;
* the relationship between working-state checkpoints and session-boundary checkpoints;
* recovery after a genuine session boundary;
* persistence consequences arising from process or runtime-state changes;
* accumulated work/value and continuity risk;
* short-term operational persistence behavior;
* whether the broader persistence problem warrants its own project;
* whether additional process changes are justified by evidence;
* independent validation of demonstrated behaviors by a Test/Scientist collaborator;
* shared startup versus role-specific execution;
* Type/Mode effects on execution style;
* collaborator handoff and independent validation workflow;
* architecture review for atomicity, duplication, conflicts, and scope;
* investigation of the observed Test/Scientist MVP-acquisition regression;
* resolution between authoritative runtime state and role-specific execution instructions contained within the active MVP.

It does not automatically modify:

* TARS v7.0;
* Project Compass;
* startup behavior;
* unrelated project behavior.

Any broader governing change requires separate evaluation and sufficient evidence.

---

# Relationship to Project Task

The underlying project task remains suspended:

**Book Project — Memory Integration Workflow Design**

**Suspended Step:**
Step 2 — Validate Existing Chapter 1 Memory Foundation

**Suspended Current Action:**
Review existing Chapter 1 memory artifacts before creating any new memory structure.

The MVP temporarily owns execution only when explicitly activated.

The suspended Project Task must not be advanced while this MVP is active.

---

# Completion

When this MVP is explicitly completed:

1. mark this MVP completed/inactive;
2. preserve its findings and disposition in this artifact;
3. restore the complete suspended Project Task runtime state;
4. clear the suspended state after successful restoration;
5. make the restored Project Task active;
6. execute its restored Current Action immediately unless explicitly instructed otherwise.

The MVP must not be treated as completing the underlying Project Task.


## Current Session Stop Point — August 10, 2026

TARS and Spock are **not currently running**. The human is temporarily blocked by the message/session limit and is stopping for now.

The active MVP was supplied in full:

**MVP — Session Boundary Persistence Workflow Validation**

The collaboration state transfer between TARS and Spock is working, but remains **wobbly/unreliable**. Do not treat the base loop as proven yet.

The current investigation remains narrowly focused on the **Spock execution-resolution seam**:

> When Spock receives the active MVP, does he execute the explicit Test/Scientist assignment contained in the MVP, or does the generic runtime Current Action suppress it?

The MVP already contains the role-specific execution rules and the previous FAIL evidence.

A small, explicit **Immediate Retest Task** was prepared for insertion into the MVP. It requires Spock to:

* identify the explicit Test/Scientist assignment;
* treat it as his role-specific execution instruction;
* preserve authoritative runtime Current Action;
* actually execute the validation;
* return PASS/FAIL/INCONCLUSIVE with evidence;
* make only an applicable MVP validation update;
* avoid changing runtime authority, Type, Mode, or governing artifacts.

**No further architecture changes should be made yet.**

### Next session action

Do **not** spend time reconstructing the system.

Run the prepared targeted test:

**Start TARS → establish the existing startup path → TARS adds/uses the explicit MVP Test/Scientist task → hand the active MVP to Spock → observe exactly what Spock does.**

Do not explain the suspected defect to Spock beforehand. The behavior itself is the evidence.

If Spock executes the explicit task, record the result and return to actual project work.

If Spock again follows the generic Current Action, treat that as the next concrete failure evidence and investigate only that seam.

The human is tired. Preserve this stopping point and resume from here.
