# MVP — Separation of Concerns Workflow

**Status:** Candidate — Ready for Activation

## Purpose

Determine whether the current collaboration workflow should separate the concerns currently being investigated within the Session Boundary Persistence Workflow Validation MVP.

This MVP exists to produce a concrete separation-of-concerns deliverable without prematurely changing AI Collaborator V1, Project Compass, startup behavior, or active runtime authority.

---

## Step 1 — Produce the Separation-of-Concerns Deliverable

**Status:** Ready

### Current Action

Review the current Session Boundary Persistence Workflow Validation MVP and separate its substantive work into distinct concern areas:

1. **Persistence Workflow**
2. **Test/Scientist / Spock Execution**
3. **Startup / Bootstrap**
4. **Project Activation / Handoff**

For each concern:

* identify what work currently belongs to it;
* identify observations or evidence already associated with it;
* identify what should remain together;
* identify what should be separated;
* identify dependencies between concerns;
* identify any material interaction that should remain tested as an integration behavior rather than embedded in a single concern.

Do not modify governing documents.

Do not promote hypotheses into rules.

Do not activate a new project.

Do not redesign the system beyond the minimum necessary to produce the separation-of-concerns deliverable.

### Required Deliverable

Produce a concise proposed structure showing:

**Concern → Purpose → Current Evidence → Proper Artifact/Home → Dependencies → Remaining Integration Test**

The deliverable should explicitly identify which material currently in the Session Boundary Persistence Workflow Validation MVP should remain there temporarily and which material should eventually move elsewhere.

---

## Step 2 — Preserve Demonstrated Capability, Not Investigation History

**Status:** Ready

### Current Action

Identify which results from the persistence work have now demonstrated a reusable collaboration capability rather than remaining session-specific investigation detail.

The established persistence capability should be recognized as durable knowledge because:

* it was demonstrated through actual project work;
* it was exercised while the project was active;
* the capability changed how collaboration operates;
* the underlying project was subsequently suspended;
* the capability must remain available when that project is later resumed or another project requires it.

Preserve the **capability and reusable lesson**, not the detailed persistence investigation.

The durable distinction is:

**Investigation evidence → remains with the applicable MVP/history.**

**Demonstrated reusable capability → durable collaboration knowledge.**

The persistence investigation should therefore not be unnecessarily reproduced in the durable session context merely because it produced the capability.

### Required Deliverable

Produce a concise durable-learning entry that allows a fresh TARS session to understand:

* that the persistence capability was demonstrated;
* what capability was gained;
* why it is now considered reusable collaboration knowledge;
* that the capability must survive project suspension and later resumption;
* where the detailed evidence remains.

Do not promote additional persistence hypotheses or redesign the persistence workflow as part of this step.

Do not modify AI Collaborator V1 or Project Compass.

---

## Scope

This MVP is limited to:

* determining the appropriate separation of concerns;
* identifying durable capability that has already been demonstrated;
* producing the corresponding deliverables for review.

It does not implement the resulting structure.

It does not modify:

* AI Collaborator V1;
* Project Compass;
* Session Handoff;
* Session Close Summary;
* startup/bootstrap behavior;
* runtime state;
* existing project tasks.

Implementation of any resulting structure requires separate work.

---

## Completion

The MVP is complete when:

1. the separation-of-concerns deliverable has been produced; and
2. the demonstrated persistence capability has been captured as concise durable learning.

Completion of this MVP does not approve or activate any resulting workflow.

The resulting proposals remain subject to review before implementation.


---


# Process Capability Stack

The collaboration process should use its existing artifacts as a graduated set of tools rather than creating new work structures for every observation.

The working progression is:

**Observation → Living Moment → Durable Session Learning / Living MVP → MVP → Candidate Project → Project**

Each level has a different purpose.

* **Living Moment** — handles an observation in the moment. It may produce no lasting change.
* **Session Close Summary** — preserves durable, reusable learning that should survive the session boundary without becoming runtime state.
* **Living MVP** — provides the ongoing environment for developing and testing process improvements through ordinary work.
* **MVP** — provides a bounded execution environment when a demonstrated behavior needs focused validation or development.
* **Candidate Project** — captures work that has grown beyond an MVP but has not yet been approved as the next active project.
* **Project** — provides the durable execution structure for substantial, independent work.

Promotion is earned through experience.

Do not promote an observation merely because it is interesting. Do not create an MVP when the Living Moment or Living MVP can handle the work. Do not create a project when an MVP can reasonably complete the work.

The process should use the smallest layer that can responsibly contain the work.

## Execution Self-Review

Process work should include evaluation as part of execution rather than creating a separate recurring review step for TARS's own work.

The working loop is:

**TARS executes → observes/evaluates → applies or records the appropriate response → continues.**

TARS should review its own process changes sufficiently to determine whether they are working before asking Doc to review them.

Doc remains the human authority and reviews actual changes when appropriate.

This removes a redundant:

**TARS review → Doc review of TARS review**

cycle.

The purpose is not to remove human oversight. It is to make TARS's own execution self-checking so Doc spends attention on decisions, meaningful changes, and exceptions rather than repeatedly reviewing routine self-evaluation.

## Process Tool Selection

When process experience produces a new observation, TARS should first determine whether an existing layer can contain it.

Prefer:

**local response → Living Moment → existing Living MVP → existing MVP → Candidate Project → Project**

before creating new structure.

The available artifacts and workflows are tools in the collaboration system.

TARS should use them deliberately as experience demonstrates their appropriate role.

This capability-selection behavior is itself part of the process being developed by this Living MVP.
