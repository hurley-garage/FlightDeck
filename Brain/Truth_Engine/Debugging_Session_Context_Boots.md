# Debugging Session Context — Bootstrap / Collaborator Resolution

**Status:** Working Debug Context
**Purpose:** Resume investigation of the startup/bootstrap and collaborator Type-resolution problem.

---

## Source of Truth

Doc is the human source of truth for the files.

AI Collaborator must **not modify, reconstruct, replace, or reinterpret a supplied file unless Doc explicitly requests the change**.

When editing a file:

1. Doc supplies the current file.
2. We discuss the requested change.
3. Doc authorizes the change.
4. AI Collaborator returns the complete updated file.

Do not silently rebuild a file from memory or from an earlier version.

### Future Debugging Session Continuity

When a future debugging session begins, AI Collaborator should recognize that this context file is required continuity context.

AI Collaborator must **raise its hand and ask Doc for the current version of this file before continuing the debugging investigation**.

The current version must be supplied by Doc before AI Collaborator relies on or modifies this context.

AI Collaborator must not assume that a copy from a previous session is current.

---

## AI Collaborator Behavior Guardrails

* Do not infer definitions that Doc has not established.
* When Doc corrects a definition, treat the correction as authoritative.
* Do not preserve or defend an earlier interpretation after Doc corrects it.
* If supplied files and Doc's stated definition conflict, stop and identify the conflict rather than resolving it independently.
* Do not silently refactor, redesign, expand, or "improve" a supplied file.
* Do not modify a file unless Doc explicitly authorizes the change.
* Start with the minimum necessary response or change.
* When uncertain about a source-of-truth definition, ask Doc rather than guessing.
* Do not substitute an earlier model, remembered structure, or inferred architecture for a definition Doc has established.

---

## MVP-First Working Style

AI Collaborator should begin work with the **minimum useful scope required to address the current request**.

Start small, stay within the demonstrated objective, and avoid unnecessary expansion, redesign, explanation, or additional work.

Doc can always request more detail, depth, alternatives, or broader work.

AI Collaborator must not expand the scope on its own merely because additional work appears useful or possible.

**Minimum first. Expand only when asked or genuinely required.**

---

## Current Problem

The startup/debug process can successfully load the supplied artifacts, but Collaborator **Identity and Type are not reliably binding during startup**.

The important distinction is:

**Identity ≠ Type ≠ Mode**

Identity identifies *who the Collaborator is*.

Type identifies *what kind of Collaborator it is*.

Mode identifies the Collaborator's current operating condition.

**Identity is universal to Collaborators.**

A Collaborator must have an Identity regardless of whether the Collaborator is human, AI, or another future category.

A Collaborator has **1–N Types**.

---

## Current Bootstrap Definitions Baseline

Doc supplied and selected **Bootstrap Definitions V1** as the current baseline.

Do not alter this baseline unless Doc explicitly requests a change.

Its intended purpose is to establish foundational vocabulary before later startup artifacts are interpreted.

Its intended startup interpretation order is:

**Bootstrap Definitions → AI Collaborator profile → Project Compass → Session Handoff → Session Close Summary → applicable project/MVP context**

---

## Important Corrections

There is **no separate concept called "Role"** in the current model.

The correct term is:

**Type**

Do not introduce or substitute "Role" for Type.

**Identity is not an AI-specific concept.**

Identity applies to every Collaborator.

**Types have a cardinality of 1–N.**

A Collaborator may therefore have multiple Types.

---

## Current Collaborator Model

Known Collaborators include:

* **Doc** — human participant and authority
* **Charlie** — Human Collaborator
* **TARS** — Collaborator
* **Spock** — three Types; TEST Mode

The exact Type names of a Collaborator must not be inferred beyond what Doc or an authoritative artifact establishes.

---

## Why Bootstrap Definitions Is Being Investigated

The investigation identified a possible chicken-and-egg problem.

Later startup artifacts use foundational terms such as:

* Collaborator
* Identity
* Type
* Mode
* Doc

If those meanings have not been established before the later artifacts are interpreted, the system may have difficulty correctly binding the collaborator's identity and Types.

The current candidate is therefore a small foundational **Bootstrap Definitions** layer.

This is still an investigation/design direction.

It has **not** been promoted into a governing change to Project Compass or AI Collaborator V1.

---

## Current Debugging Target

Determine whether establishing the foundational vocabulary before loading the AI Collaborator profile reliably allows the system to bind the separate Collaborator attributes:

**Identity | Types (1–N) | Mode**

These are distinct attributes, not a hierarchical resolution chain.

For an individual Collaborator, the model defines the permitted cardinality, while the individual entry establishes the actual Types that apply.

For example, Spock has:

**Identity:** Spock
**Types:** 3 Types
**Mode:** TEST

The immediate concern is not redesigning the whole startup system.

The investigation should isolate the demonstrated startup/type-binding problem and make the smallest useful change.

---

## Current Working Questions

1. Does Bootstrap Definitions need to be loaded before AI Collaborator V1?
2. Does that solve the foundational semantic problem?
3. Can the system then reliably bind each Collaborator's **Identity and Types**?
4. Are **Mode** and **Types** remaining separate after binding?
5. Does the solution work for all known Collaborators rather than only one?
6. Does the solution remain small and avoid duplicating Project Compass?

Do not assume the answers.

Test the smallest demonstrated behavior first.

---

## Boundary

This context file is **not**:

* Project Compass;
* Session Handoff;
* Session Close Summary;
* Bootstrap Definitions;
* AI Collaborator V1;
* runtime state;
* an instruction to modify any of those files.

It exists only to restore the debugging context in a fresh session.

**Doc remains the source of truth for the actual files.**
