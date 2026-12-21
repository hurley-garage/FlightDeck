# MVP Task Switch Procedure

## Purpose

Define the exact execution steps for switching from one MVP task to another while preserving the suspended Active Task.

---

# Preconditions

Before beginning:

1. A new MVP task has been identified.
2. The current Session Handoff file is available.
3. The Active Task must not be changed during this procedure.

---

# Execution Steps

## Step 1 — Check Active MVP State

Open:

Session_Handoff.md

Locate:

Active MVP

Determine whether an Active MVP task currently exists.

---

## Step 2A — Active MVP Exists

If an Active MVP exists:

1. Record the current MVP task filename.
2. Update Session Handoff:
   - Replace the old MVP filename with the new MVP filename.
   - Set the new Active MVP Status to:

     In Progress

3. Move the old MVP task file to the completed MVP folder.
4. Do not modify the old MVP task file contents.

---

## Step 2B — No Active MVP Exists

If Active MVP is None:

1. Replace None with the new MVP task filename.
2. Set the new Active MVP Status to:
   
   In Progress

3. Do not move any file.
4. Do not modify the Active Task.

---

# Validation

After the switch:

Confirm:

- Active Task is unchanged.
- Active Task status is unchanged.
- Active MVP references the new MVP task.
- New MVP status is In Progress.
- Previous MVP file is in the completed folder if one existed.

---

# Prohibited Actions

Do not:

- restore the Active Task
- complete the MVP task
- edit MVP task content
- create history reports
- change Project Compass rules
- modify unrelated project documents

---

# Completion Condition

The MVP switch is complete when:

- Session Handoff points to the new MVP task.
- Previous MVP task has been archived if applicable.
- Execution continues using the new MVP task.