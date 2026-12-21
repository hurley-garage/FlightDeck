# TARS Runtime Architecture — Working Understanding

The following defines the current shared understanding of the runtime architecture and should be used when auditing or modifying the Project Compass and Session Handoff.

## Core Document Roles

**Project Compass**
Defines the governing startup, transition, completion, restoration, and runtime-integrity rules. It does not contain runtime state.

**Session Handoff**
The living, authoritative snapshot of current runtime state. It is replaced each session rather than used as an accumulating history.

**Suspended Project Task**
Temporary operational storage containing the complete project runtime state required to resume the project exactly after an MVP finishes.

**History**
Static archival snapshots. Once a history snapshot is created, it does not change. History may be retrieved or referenced at any point, but it is never a source of live runtime state and must never be used to reconstruct a task that already exists in Suspended Project Task.

**Project Documents**
Define project-specific content, goals, procedures, and requirements used to perform current actions.

## Runtime Lifecycle

The intended core lifecycle is:

**Project Active → MVP Transition → MVP Active → MVP Completion → Project Restored → Restored Current Action Executed**

MVP activation is a **state transition**, not an execution request.

MVP completion is a **state transition** that results in restoration of the suspended project.

There is no persistent runtime state called **MVP_COMPLETED_AWAITING_RESUMPTION**. That concept is not part of the runtime model.

Once the MVP is completed:

* The MVP is no longer an active runtime task.
* Its relevant history may remain archived.
* The suspended project state is restored from **Suspended Project Task**.
* The restored project becomes the Active Task.
* Its restored Current Action becomes eligible for execution.
* Session Handoff is updated to reflect the resulting live state.

## Manual and Automatic MVP Behavior

Manual and automatic MVP transitions are different **triggers**, not different runtime architectures.

Manual and automatic MVP completion are likewise different **triggers**, not different restoration architectures.

Both should converge on the same underlying transition, completion, and restoration procedures.

## State Integrity

Runtime state must never be reconstructed from history when the required state exists in Suspended Project Task.

History may inform or support execution, but history does not establish runtime state.

The Suspended Project Task must preserve enough information to resume the suspended project exactly where it stopped.

## Rule Architecture

Rules should remain localized according to their responsibility.

* **Startup rules** determine the current runtime state and dispatch the appropriate lifecycle behavior.
* **MVP Transition rules** govern entry into an MVP.
* **MVP Completion rules** govern completion of an MVP.
* **Restoration rules** govern exact restoration of the suspended project.
* **Runtime Integrity rules** protect state preservation and continuity.
* **Session Handoff** records the resulting live runtime state.

Rules should reference other rules only where execution crosses an actual lifecycle boundary.

When a collision is discovered, repair the interface between the affected rules rather than unnecessarily rewriting or merging unrelated rule sections.

## Audit Principle

Before modifying the Project Compass, identify the exact behavioral collision.

Analyze each issue as:

**Existing Rule → New Rule → Conflict → Minimal Correction**

Preserve working architecture and existing behavior wherever possible.
