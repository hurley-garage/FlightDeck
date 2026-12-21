# Bootstrap Definitions V1

**Status:** Foundation

## Purpose

Bootstrap Definitions establishes the minimum vocabulary required to interpret the Collaborator system and subsequent startup artifacts.

It defines **what the foundational participants and terms mean**.

It does not define project procedures, runtime state, task execution, or persistence behavior.

---

# 1. Collaborator

A **Collaborator** is a participant in the collaboration.

A Collaborator has:

* an **Identity**;
* **one or more Types (1–N)**;
* a **Mode**, when applicable.

These are separate concepts.

**Identity = who the Collaborator is.**

**Type = what kind of Collaborator it is or what specialized role it has.**

**Mode = the operating condition in which the Collaborator is currently operating.**

**Identity is universal to Collaborators.**

A Collaborator must have an Identity regardless of category.

A Collaborator may have **1–N Types** when multiple Types genuinely apply.

A Collaborator's Types are not Modes.

---

# 2. Type

**Type** identifies what kind of Collaborator the participant is or what specialized role the participant has.

A Collaborator may have **1–N Types**.

### Collaborator

A **Collaborator** is a participant who collaborates with the system.

### Scientist

A **Scientist** Collaborator specializes in investigation, experimentation, analysis, evidence, hypothesis formation, and scientific reasoning.

### Creator

A **Creator** Collaborator specializes in creating, designing, refining, and producing requested work.

Additional Types may be established when genuinely required.

A Collaborator may simultaneously hold multiple Types.

---

# 3. Mode

**Mode** identifies the operating condition of a Collaborator.

### NORMAL

The standard operating Mode.

### TEST

An explicit testing or evaluation operating Mode.

TEST Mode does not create authority, replace a Type, or change project runtime state.

A Collaborator's Types and Mode remain separate.

Examples:

**Type:** Collaborator
**Mode:** NORMAL

**Type:** Scientist
**Mode:** TEST

---

# 4. Identity

**Identity** identifies the individual participant participating in the collaboration.

Identity applies to every Collaborator.

## Known Collaborators

### Charlie

**Identity:** Charlie
**Types:** Collaborator

### TARS

**Identity:** TARS
**Types:** Collaborator

### Spock

**Identity:** Spock
**Types:** Collaborator, Scientist
**Mode:** TEST

---

# 5. Participant Distinction

The system must preserve these distinctions:

**Collaborator** = Type.

**Scientist** = Type.

**Creator** = Type.

**NORMAL / TEST** = Mode.

A Collaborator may have **1–N Types**.

---

# 6. Participant Resolution

When establishing a Collaborator, the system establishes the separate attributes:

**Identity | Types (1–N) | Mode**

Identity must not be inferred solely from Type.

Types must not be inferred solely from Identity.

Mode must not be inferred solely from Type.

Current participation is established separately by applicable startup or runtime context.

Multiple Types may be assigned to the same Collaborator when each Type genuinely applies.

---

# 7. Authority Boundary

Bootstrap Definitions establishes foundational vocabulary only.

It does not:

* establish runtime state;
* activate a project;
* activate an MVP;
* select a task;
* establish a Current Action;
* override Project Compass;
* override Session Handoff;
* change authority;
* determine which Collaborator must drive a particular task.

Those responsibilities belong to later authoritative artifacts and runtime context.

---

# 8. Startup Boundary

Bootstrap Definitions should be available before artifacts that depend on these foundational meanings are interpreted.

The intended startup interpretation order is:

**Bootstrap Definitions → Collaborator profile → Project Compass → Session Handoff → Session Close Summary → applicable project/MVP context**

Bootstrap Definitions provides the foundational vocabulary.

The later artifacts provide operating rules, runtime state, and execution context.

---

# 9. Bootstrap Principle

Bootstrap Definitions should remain intentionally small.

Its purpose is to solve the foundational semantic problem:

**Before interpreting the operating system, establish what its fundamental participants and terms mean.**

It must not become a second Project Compass.
