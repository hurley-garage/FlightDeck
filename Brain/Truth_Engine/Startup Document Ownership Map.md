# Startup Document Ownership Map

**Status:** Living foundation document

**Purpose:**

Define the ownership and responsibility of documents involved in AI collaboration startup.

This document prevents duplication, unclear responsibilities, and accidental mixing of runtime state, project knowledge, process discovery, future work, and historical records.

The goal is not to load everything.

The goal is to restore the information required to understand:

* how we operate;
* where the work currently stands;
* what the previous session learned that may matter now;
* what should happen next.

---

# Core Principle

Startup should restore the correct working position.

It should answer:

> "What matters now, what did the previous session learn that matters now, and what should happen next?"

Startup should not attempt to reload the entire project history.

---

# Document Architecture

```text
Project Compass
        |
        |  Governing collaboration and execution rules
        |
        v

Session Handoff
        |
        |  Authoritative runtime state
        |
        v

Session Close Summary
        |
        |  Previous-session startup feedback
        |
        v

Active Collaboration
```

Supporting documents remain available outside the startup runtime path:

```text
Project Documents
        |
        |  Project-specific knowledge and procedures

MVP Artifacts
        |
        |  Experiment definitions and evidence

Process Discovery Records
        |
        |  Emerging process observations

Session Backlog
        |
        |  Future work

History / Archives
        |
        |  Historical reference
```

---

# Document Ownership Table

| Document                  | Purpose                                                        | Primary Question                                         | Startup Role            |
| ------------------------- | -------------------------------------------------------------- | -------------------------------------------------------- | ----------------------- |
| Project Compass           | Governing collaboration and execution rules                    | How do we operate?                                       | Required                |
| Session Handoff           | Authoritative runtime state                                    | Where are we now and what happens next?                  | Required                |
| Session Close Summary     | Concise previous-session feedback relevant to the next session | What did the previous session learn that may matter now? | Startup-support context |
| Project Documents         | Project-specific content, goals, and procedures                | What is this project about and how does it work?         | As required             |
| MVP Artifacts             | Bounded experiments and their evidence                         | What are we testing and what did it show?                | As required             |
| Process Discovery Records | Emerging process observations and discoveries                  | What are we learning about the process?                  | As required             |
| Session Backlog           | Future workflow possibilities                                  | What could we work on later?                             | Not startup-driving     |
| History / Archives        | Static historical reference                                    | What happened previously?                                | Not startup-driving     |

---

# Document Responsibilities

## Project Compass

Purpose:

Defines the shared collaboration and execution rules.

Contains:

* operating rules;
* collaboration boundaries;
* document authority;
* runtime-state rules;
* MVP activation and restoration rules;
* minimal-change and evolution rules.

Does not contain:

* current runtime state;
* project-specific execution state;
* session history.

Answers:

> "How do we operate?"

---

## Session Handoff

Purpose:

Defines the authoritative runtime state required for continuation.

Contains the current execution position, including:

* Runtime Mode;
* Active Task;
* Active Task Status;
* Current Step;
* Current Step Status;
* Current Action;
* Active MVP state, when applicable;
* Suspended Project Task state, when applicable;
* other state required for exact continuation.

Does not contain:

* historical session notes;
* general process discovery;
* future work;
* archival history.

Answers:

> "Where are we now, and what happens next?"

The Session Handoff is the authoritative record of current runtime state.

---

## Session Close Summary

Purpose:

Provides a concise bridge between sessions.

Contains only information from the previous session that may materially help the next session understand the recent learning or continue the work intelligently.

May contain:

* important discoveries;
* newly demonstrated behavior;
* unresolved questions;
* important context that would otherwise be easy to lose;
* likely next work.

Does not contain:

* authoritative runtime state;
* a replacement for Session Handoff;
* accumulated session history;
* complete conversation transcripts;
* the project backlog.

The file is replaced at the end of each session rather than accumulated as history.

Answers:

> "What did the previous session learn that may matter now?"

The Session Close Summary is supporting startup context only. It does not establish or override runtime state.

---

## Project Documents

Purpose:

Define project-specific content, goals, architecture, procedures, and knowledge.

They are retrieved when required by the active work.

They do not automatically establish runtime state.

Answers:

> "What is this project and how does its work operate?"

---

## MVP Artifacts

Purpose:

Define and preserve bounded MVP experiments.

Contain:

* experimental questions;
* scope;
* evidence;
* observations;
* experimental results;
* candidate process behavior.

They do not automatically activate an MVP.

Answers:

> "What are we testing, and what did the experiment demonstrate?"

---

## Process Discovery Records

Purpose:

Preserve emerging process discoveries until they are sufficiently demonstrated to justify formalization.

Contain:

* observations;
* discovered behaviors;
* process questions;
* evidence from actual work;
* emerging patterns.

They do not control runtime execution.

Answers:

> "What are we learning about how the process actually works?"

---

## Session Backlog

Purpose:

Maintain future workflow possibilities.

Contains:

* candidate work;
* future tasks;
* deferred work;
* improvements;
* ideas awaiting selection.

Does not drive startup execution.

Answers:

> "What could we work on later?"

---

## History / Archives

Purpose:

Preserve static historical reference.

Contains:

* previous states;
* historical records;
* completed material;
* archival evidence.

History may be consulted when required but does not establish or modify runtime state.

Answers:

> "What happened previously?"

---

# Startup Context

The current governing startup rule is defined by Project Compass.

The required startup context is:

1. **Project Compass**

   * establish governing operating rules;

2. **Session Handoff**

   * establish authoritative runtime state.

The Session Close Summary is a **startup-support artifact** identified by the current architecture.

Its intended role is to provide concise previous-session learning to the next session without becoming another runtime authority.

The mechanism by which this supporting artifact is automatically retrieved during startup must be established by the governing startup process before it can be treated as an automatic startup behavior.

---

# Startup Loading Principle

Startup should distinguish three different information roles:

### Governing Rules

**Project Compass**

Defines how execution operates.

### Runtime State

**Session Handoff**

Defines where execution currently is.

### Startup Feedback

**Session Close Summary**

Provides concise context learned during the previous session that may help the next session continue intelligently.

These roles must not be conflated.

---

# Runtime vs Startup Feedback vs History

**Runtime state:**

> What matters now.

**Startup feedback:**

> What the previous session learned that may matter now.

**History:**

> What happened before.

**Future planning:**

> What may happen later.

These are different information types and should remain separate.

---

# Startup Exclusions

The following should not automatically drive execution:

* Session Backlog;
* MVP candidates merely because they exist;
* historical records;
* process discovery records;
* previous conversations;
* archived project states.

These may be retrieved when required by the active Current Action or a specific runtime dependency.

---

# Authority Boundaries

The authority hierarchy is:

**Project Compass**
→ governing collaboration and execution rules

**Session Handoff**
→ authoritative current runtime state

**Session Close Summary**
→ supporting previous-session context

**Project / MVP / Process Documents**
→ knowledge, procedures, experiments, and evidence

**History**
→ archival reference

No supporting document may override the authority of Project Compass or Session Handoff.

---

# Evolution Rule

This map should reflect demonstrated architecture rather than speculative design.

A document or startup behavior should be added only when actual work demonstrates a need for it.

The current Session Close Summary concept was discovered through actual session use.

Its automatic startup retrieval is therefore a behavior to establish and test, not an assumed permanent mechanism.

---

# Final Principle

A strong AI collaboration system does not remember everything.

It restores the right information at the right time.

The startup objective is:

**Restore → Understand → Continue**

while preserving:

**Human judgment → Clear purpose → Continuous learning**

The collaboration loop remains:

**Learn → Build → Observe → Improve → Share**
