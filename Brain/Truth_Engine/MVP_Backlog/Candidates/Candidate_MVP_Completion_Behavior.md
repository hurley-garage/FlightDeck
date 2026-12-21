# Candidate — MVP Completion Behavior

## Question

What should happen to runtime state and project execution when an active MVP task is explicitly completed?

## Why This Candidate Exists

The Compass Self-Review experiment demonstrated that MVP activation, execution, completion, and project restoration are related runtime behaviors.

The current test also revealed that MVP completion is not merely the end of a temporary task. It is a transition point between the temporary MVP and the previously suspended project.

That transition deserves its own behavioral experiment rather than being resolved through assumption or wording preference.

## What We Need to Learn

Observe the actual behavior and determine:

* what happens to the completed MVP;
* when the MVP becomes inactive;
* whether the suspended project state is restored;
* whether restoration is exact;
* when the suspended state is cleared;
* which task becomes Active;
* which Current Step and Current Action are restored;
* whether the restored Current Action executes immediately;
* how execution dependencies are handled after restoration;
* what the human is told during the transition.

## Experimental Principle

Do not prescribe the desired implementation in advance.

The experiment should establish:

**what happens → what should happen → whether a behavioral rule is needed.**

## Boundary

This candidate does not authorize:

* changing Project Compass;
* changing the MVP completion behavior;
* redesigning runtime state;
* creating multiple MVP tasks;
* modifying the Book Project task.

It is a candidate for a future controlled MVP experiment.

## Promotion Question

Does this uncertainty justify a dedicated MVP experiment?

**Candidate — awaiting decision.**
