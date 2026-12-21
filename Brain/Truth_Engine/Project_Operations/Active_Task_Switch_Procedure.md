# Active Task Switch Procedure

## Purpose

Define the exact execution steps for switching from one Active Task to another while preserving project execution continuity.

---

# Preconditions

Before beginning:

1. A new Active Task has been identified.
2. The current Session Handoff file is available.
3. The current Active Task state has been reviewed.
4. Any existing MVP task state must not be changed during this procedure unless explicitly required.

---

# Execution Steps

## Step 1 — Check Active Task State

Open:

Sessio_Handoff.md

Locate:

Active Task

Determine whether an Active Task currently exists.

---

## Step 2A — Active Task Exists

If an Active Task exists:

1. Record the current Active Task reference.

2. Update Session Handoff:

   - Replace the old Active Task reference with the new Active Task reference.
   - Update the Active Task status according to the new task state.

3. Move the old Active Task file to the appropriate historical folder if required by the directory structure.

4. Do not modify the old Active Task file contents unless explicitly requested.

---

## Step 2B — No Active Task Exists

If Active Task is None:

1. Replace None with the new Active Task reference.

2. Set the new Active Task status according to the task state.

3. Do not move any file.

4. Do not modify Active MVP state.

---

# Validation

After the switch:

Confirm:

- Active Task references the new task.
- Active Task status is correct.
- Active MVP state is unchanged.
- Previous Active Task file is archived if applicable.
- No unrelated project documents were modified.

---

# Prohibited Actions

Do not:

- switch Active Task as part of an MVP transition unless explicitly required
- complete an MVP task
- restore an Active Task from an MVP transition
- edit task content during a switch
- create history reports
- change Project Compass rules
- modify unrelated project documents

---

# Completion Condition

The Active Task switch is complete when:

- Session Handoff points to the new Active Task.
- Previous Active Task has been archived if applicable.
- Execution continues using the new Active Task.