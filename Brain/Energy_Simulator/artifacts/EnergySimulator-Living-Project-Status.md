# Energy Simulator — UI Experience Update

## UI Design Goal

The next phase is not a physics expansion.

The next phase is improving the human experience of the existing simulator.

The goal:

A new user should quickly understand:

1. What am I looking at?
2. What can I change?
3. What happened?
4. Why does it matter?

The simulator should feel like a guided experiment, not a developer tool.

---

# UI Design Principles

## Organize Around User Understanding

The interface should follow the user's mental model, not the internal software architecture.

Users think:

* Laser
* Sail
* Target
* Energy movement
* Results

They do not think:

* LightSource
* ReflectionInteraction
* Measurement object

Internal architecture remains clean while the user experience uses understandable concepts.

---

## Hide Complexity, Not Capability

Use progressive disclosure.

Do not remove advanced functionality.

Instead:

* Show the most useful information by default.
* Reveal deeper controls when needed.

Avoid:

* Multiple windows
* Fragmented workflows
* Excessive visible controls

Prefer:

* One focused application experience.
* Expandable panels.
* Clear organization.

---

# Control Organization

Controls should be grouped by user intent.

Not every control needs to physically appear beside the object it affects.

The relationship should remain clear while preventing clutter.

---

## Experiment Controls

Purpose:

"What am I testing?"

Potential contents:

* Laser direction
* Sail angle
* Experiment setup
* Run Experiment
* Reset

---

## Optimization Panel

Purpose:

"Can the simulator search for a better setup?"

Potential contents:

* Search parameters
* Step size
* Optimization execution
* Optimization results

Optimization is a process applied to the experiment, not a property of an individual object.

---

## Analysis Panel

Purpose:

"What happened?"

Potential contents:

* Energy received
* Measurements
* Experiment results
* History

---

## Advanced Panel

Purpose:

"I want deeper technical information."

Potential contents:

* Physics values
* Internal calculations
* Detailed measurements

---

# State Management Rule

Avoid duplicate controls for the same simulation value.

Example:

Sail angle should have one underlying value.

Different views may display or modify that value, but multiple independent controls should not exist.

Principle:

One source of truth.

---

# Current Design Direction

Initial implementation approach:

1. Review current visualization layout.
2. Identify clutter and confusing areas.
3. Preserve working simulation architecture.
4. Introduce minimal show/hide panel behavior.
5. Improve labels and explanations.
6. Test the experience from a novice user's perspective.

---

# Updated Next Milestone

Create a first-time user experience where someone can open the simulator and understand:

* The laser provides energy.
* The sail changes energy direction.
* The target receives energy.
* The experiment can be adjusted and measured.

The simulator should teach through interaction.


# Energy Simulator — Living Project Status Update

## Current Development Phase

Phase:
Novice-user demonstration refinement

The simulator foundation is working.

The next focus is improving the user experience so a new user can understand the experiment quickly without adding unnecessary complexity.

The goal is not to expand the physics engine yet.

The goal is to create a clear, intuitive window into the existing simulation.

---

# UI Design Direction

The application should remain a single focused experience.

Avoid:

* Multiple application windows
* Floating dialogs
* Fragmented workflows
* Hidden functionality that is difficult to find

Preferred pattern:

## Show / Hide Panels

Use expandable panels to reveal complexity when needed.

Principle:

Hide complexity, not capability.

The simulator should support both:

## Novice Experience

Default view emphasizes:

* What is happening
* What can be changed
* What happened
* Why it matters

## Advanced Exploration

Optional panels provide:

* Optimization controls
* Technical details
* Additional measurements
* Deeper experiment information

---

# Initial UI Structure

Default visible:

## Experiment Panel

Purpose:
Allow simple interaction.

Examples:

* Laser direction
* Sail angle
* Run Experiment
* Reset

## Result Panel

Purpose:
Explain outcome.

Examples:

* Energy received
* Target result
* Simple interpretation

Optional panels:

## Optimization Panel

Purpose:
Allow exploration of automated searching.

Examples:

* Scan settings
* Tested angles
* Best result

## Technical Details Panel

Purpose:
Support advanced users.

Examples:

* Measurements
* Calculations
* Internal values

---

# UI Language Direction

The internal simulation model and user-facing language do not need to be identical.

Internal:

* Mirror
* LightSource
* ReflectionInteraction

User-facing:

* Sail
* Laser
* Energy path

The UI should explain concepts without requiring technical knowledge.

---

# Next Implementation Steps

1. Review current visualization layout.
2. Identify confusing labels and controls.
3. Implement minimal panel show/hide behavior.
4. Improve default novice experience.
5. Preserve physics and simulation architecture.

---

# Development Rule Reminder

Continue:

* One file at a time.
* Small targeted changes.
* Preserve working behavior.
* Avoid unrelated refactoring.

The next milestone:

A new user can open the simulator and immediately understand the experiment.
