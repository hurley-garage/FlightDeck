# Reusable Practices

## Purpose

Capture reusable practices demonstrated during Project Compass development and testing that may support the book's methodology, examples, and future process design.

---

## 1. Separate Responsibilities

Give each document, rule, task, and artifact one clear responsibility whenever practical.

Avoid combining independent responsibilities merely because they are related.

---

## 2. Define Once, Resolve Repeatedly

When a concept is used repeatedly, establish a reusable definition rather than repeatedly explaining the concept.

Use the same definition-resolution behavior wherever the concept appears.

---

## 3. Separate Design from Execution

Design the work before executing it.

When a designed task becomes a human command, construct the actual command explicitly rather than assuming the design and command are the same artifact.

**Design → Build Command → Execute**

---

## 4. Observe Before Changing

When testing or debugging:

**Observe → Capture → Compare → Decide → Change if justified → Test**

Do not change the system while trying to determine what the system actually does.

---

## 5. Preserve Known-Good Baselines

When refactoring a working system:

1. Preserve a known-good baseline.
2. Make the smallest effective change.
3. Test the changed behavior.
4. Compare against the baseline.
5. Establish a new baseline only after verification.

---

## 6. Use Clean Sessions for Behavioral Tests

When testing session behavior, start from the intended startup context and avoid supplying information that the system is supposed to derive or resolve itself.

A clean test reveals what the system actually communicates without coaching.

---

## 7. Separate Evidence from Interpretation

**Raw observation is evidence.**

Interpretation comes afterward.

Keep the two separate so that conclusions do not accidentally become rewritten versions of what actually happened.

---

## 8. Use Localized Indexes

Put navigation information at the level where it is most naturally understood.

For artifact collections:

* the folder provides location;
* the filename provides identity and sequence;
* the localized index provides concise descriptions;
* the artifact contains the substantive content.

Do not repeat administrative metadata inside every artifact when the surrounding structure already provides it.

---

## 9. Keep Artifacts Purpose-Specific

A reusable process may produce several small artifacts rather than one large document.

For example:

**Design → MVP → Command → Observation → Decision → Change/Verification**

Each artifact should perform one job.

---

## 10. Preserve Human Ownership

The system may support analysis, execution, testing, and refinement.

The human remains the source of purpose, decisions, approval, and ownership.

Automation should make human-directed work clearer and more reliable, not silently replace the decision.
