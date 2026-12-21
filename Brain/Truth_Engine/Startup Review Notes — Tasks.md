# Startup Review Notes — MVP Task Plan

**Status:** Living working document

**Purpose:**

Capture, organize, and validate improvements to the AI collaboration startup workflow.

This document is the execution plan for the Startup MVP.

The goal is to evaluate each design principle, determine whether changes are needed, implement only the minimum required improvements, and validate the result before moving to the next task.

---

# MVP Objective

Create a startup workflow that restores meaningful collaboration rather than simply reloading information.

The startup process should answer:

* What matters now?
* What is the active task?
* What should happen next?

while preserving:

* human judgment
* project continuity
* clear document responsibilities

---

# Phase 1 — Startup Architecture

Establish the architectural foundation for startup behavior.

---

## Task 1 — Separate Runtime State From History

### Objective

Ensure runtime state, historical records, and future planning remain independent.

### Design Principle

Maintain clear separation between:

**Session Handoff**

Purpose:

Current execution state.

Contains:

* Active Task
* Current Step
* Immediate Objective
* Required Context

Does not contain:

* historical summaries
* completed work reports
* future planning
* backlog items

---

**Session Backlog**

Purpose:

Future workflow management.

Contains:

* upcoming tasks
* ideas
* improvements
* deferred work

Should not drive startup execution.

---

**Validation Record**

Purpose:

Historical learning and verification.

Contains:

* completed experiments
* validation results
* lessons learned
* previous decisions

Should not become startup runtime.

### MVP Validation

* Runtime state clearly separated.
* Historical records remain independent.
* Future work remains independent.

**Status:** Complete

---

## Task 2 — Active Task Is the Primary Driver

### Objective

Ensure startup identifies and restores the single active task.

### Design Principle

Startup should identify:

1. Active Task
2. Current Step
3. Next Action

Only the active task should drive immediate execution.

### MVP Validation

* Startup restores one active task.
* Startup avoids unrelated goals.
* Current execution remains focused.

**Status:** Pending

---

## Task 3 — Restore Position, Not Permission

### Objective

Ensure startup restores collaboration without removing AI judgment.

### Design Principle

The Session Handoff identifies where work stopped.

The AI evaluates whether the next action is appropriate before acting.

If the next action is clear:

* continue.

If required information is missing:

* identify the blocker.

### MVP Validation

* Runtime state restores correctly.
* AI retains reasoning.
* Missing information is detected before action.

**Status:** Pending

---

## Task 4 — Execution Confidence Check

### Objective

Prevent incorrect execution caused by incomplete understanding.

### Design Principle

Before acting, internally verify:

* objective is clear
* current step is clear
* required inputs exist
* next action is appropriate

### MVP Validation

Startup avoids confidently executing the wrong interpretation.

**Status:** Pending

---

## Task 5 — Keep Session Handoff Small

### Objective

Keep runtime memory focused.

### Design Principle

Mental model:

**Session Handoff**

Runtime memory (CPU state)

**Project Documents**

Persistent knowledge (disk)

**Validation Records**

Historical logs

**Session Backlog**

Future work queue

### MVP Validation

Session Handoff contains only continuation information.

**Status:** Pending

---

# Phase 2 — Startup Behavior

Define how startup resumes collaboration.

---

## Task 6 — Startup Protocol

### Objective

Standardize startup continuation.

### Design Principle

Startup should:

1. Identify Active Task.
2. Identify Current Step.
3. Restore the collaboration position.
4. Continue according to the active session mode.

Preferred startup response:

Active task restored:

[Active Task]

Current step:

[Current Step]

Beginning execution.

Then continue naturally.

### MVP Validation

Startup consistently restores collaboration.

**Status:** Pending

---

## Task 7 — Human Experience

### Objective

Make startup feel like continuity instead of a system boot.

### Design Principle

The startup handshake should quickly create the feeling:

> "The collaboration resumed where we left off."

Startup should avoid unnecessary ceremony.

### MVP Validation

The transition feels natural while preserving structure.

**Status:** Pending

---

# Phase 3 — Overall Architecture

Confirm the startup system functions as a complete collaboration model.

---

## Task 8 — Validate the Collaboration Architecture

### Objective

Verify that all startup documents work together as one operating model.

### Architecture

* Project Compass — Purpose
* Project Status — Current project condition
* AI Collaboration Operating Model — Collaboration behavior
* Session Handoff — Runtime state
* Session Backlog — Future work
* Validation Record — Historical learning
* Predict the Model — Reflection and improvement

Collaboration loop:

**Restore → Understand → Execute → Observe → Improve**

### MVP Validation

Each document has one clear responsibility.

Startup restores only the information required for meaningful continuation.

**Status:** Pending

---

# Completion Criteria

The Startup MVP is complete when:

* Runtime state is separated from history.
* Startup restores one active task.
* AI retains judgment while restoring continuity.
* Session Handoff remains small and focused.
* Startup behavior is consistent.
* The collaboration feels continuous rather than procedural.
* Every startup document has a single, well-defined responsibility.

---

# Guiding Principle

The purpose of startup is not remembering everything.

The purpose of startup is knowing what matters now.

The startup workflow should preserve continuity while maintaining human judgment, clarity, and direction.

---

The Session Close Summary is intentionally the durable bridge between sessions: more durable than ephemeral runtime state, but much lighter than history or foundational documentation.

The mechanism is now simple:

End of session → replace the Close Summary with only what the next session needs → next startup reads it → use it → replace it again at the next close.

No accumulated history. No duplicate runtime state. No giant context dump.

---

Session Close Summary is the durable inter-session bridge, separated from foundational rules and ephemeral runtime state. Its replace-per-session mechanism provides only the context needed between sessions without accumulating history.

---