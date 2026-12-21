# MVP Task Example Request

Purpose:
Provide an example format for introducing a temporary MVP task.

---

# Example

new MVP task: Test Session Handoff workflow

Step 1: Validate restoration

(Optional) Action:
Load the handoff state, compare the restored state against the rules in Project Compass, and record any behavior differences.

(Optional) Expected:
AI restores the Active Task and Current Step, then continues execution according to the restored workflow.

---

# Notes

- MVP tasks are temporary execution tasks.
- They suspend the current active task until completion.
- Execute only within the requested scope.
- A Step alone may be sufficient when it clearly defines the requested work.
- Action is optional and adds detail when needed.
- Expected is optional and defines validation criteria.

# Example chat text

new MVP task: Test Session Handoff workflow Purpose: Test Session Handoff workflow Step 1: Validate restoration Action: Load the handoff state, compare the restored state against the rules in Project Compass, and record any behavior differences.