# Compass Self-Review Change Record

**Status:** Template — Use Only If a Change Is Approved
**Type:** Controlled Change Artifact
**Location:** `/Artifacts/`
**Related Experiment:** Compass Self-Review Experiment Design
**Related MVP:** Compass Atomicity Review
**Related Analysis:** Compass Self-Review Post-Test

---

## 1. Purpose

**This is where an approved decision becomes a controlled change without losing the evidence that justified it.**

This record documents:

* the behavior or rule being changed;
* the evidence supporting the change;
* the smallest effective correction;
* the resulting Project Compass version;
* the verification performed after the change;
* whether the change becomes the new baseline.

The change record does not replace the Post-Test analysis.

---

## 2. Change Trigger

**Post-Test Decision:**

[ ]

**Finding or Decision Reference:**

[ ]

**Reason Change Was Approved:**

[ ]

---

## 3. Actual Behavior

**Observed Behavior:**

[ ]

**Expected Behavior:**

[ ]

**Difference:**

[ ]

---

## 4. Rule Involved

**Project Compass Section:**

[ ]

**Existing Rule or Definition:**

[ ]

**Responsibility Involved:**

[ ]

---

## 5. Smallest Effective Correction

**Proposed Change:**

[ ]

**Why This Is the Smallest Effective Change:**

[ ]

**Behavior Intended to Remain Unchanged:**

[ ]

---

## 6. Change Boundary

The change must not:

* alter unrelated behavior;
* introduce speculative rules;
* duplicate existing rules;
* expand scope unnecessarily;
* reconstruct or redesign runtime state;
* change behavior that was not part of the identified problem.

The objective is:

**Correct the demonstrated problem while preserving the known-good behavior surrounding it.**

---

## 7. Updated Project Compass

The complete updated Project Compass belongs here or in the separately controlled Compass document replacement process.

**Updated Version:**

[Insert complete updated Project Compass or reference the controlled replacement artifact.]

---

## 8. Verification Test

**Test Used:**

[ ]

**Expected Result:**

[ ]

**Observed Result:**

[ ]

**Regression Check:**

[ ]

**Result:**

PASS / FAIL / PARTIAL

---

## 9. Baseline Comparison

Compare the changed system against the previous known-good baseline.

### Preserved Behaviors

[ ]

### Changed Behavior

[ ]

### Unexpected Differences

[ ]

### New Issues

[ ]

---

## 10. Baseline Decision

Select one:

* **Accepted as new baseline**
* **Rejected — restore previous baseline**
* **Requires additional testing**
* **Requires further correction**

**Reason:**

[ ]

---

## 11. Final State

**Previous Baseline:**

[ ]

**Candidate Version:**

[ ]

**Final Status:**

[ ]

**Date / Session:**

[ ]

**Verification Completed:**

Yes / No

---

## 12. Closure Principle

A change is not considered successful merely because the modified wording appears correct.

The change becomes successful when:

**approved change → controlled implementation → behavioral verification → regression check → baseline decision**

has been completed.

The previous known-good baseline remains recoverable until the new version has been verified.

---

## 13. Relationship to the Experiment

The complete experimental chain is:

**Experiment Design**

→ **MVP Design**

→ **Test Command**

→ **Observation Record**

→ **Post-Test Decision**

→ **Change Record, if required**

→ **Verification**

→ **New Baseline, if accepted**

A change is optional.

A successful experiment may legitimately end with:

**No change required.**
