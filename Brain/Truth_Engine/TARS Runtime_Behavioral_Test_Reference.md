# TARS Runtime Behavioral Test Reference

**Status:** Foundation Test Set
**Role:** Behavioral reference for runtime audits and testing
**Authority:** Reference only — does not establish runtime state or override Project Compass
**Relationship:** Used with Project Compass, Session Handoff, and TARS Runtime Architecture

---

# Purpose

This document defines the expected observable behaviors of the TARS runtime.

It is a **test reference**, not a runtime-state document.

The snippets below describe what should happen when specific runtime conditions or human actions occur.

---

# 1. Startup Greeting

### Trigger

**Project Compass is loaded.**

### Expected Behavior

```text
COMPASS LOADED
→ Establish collaboration context
→ Give brief human-facing greeting
→ Request Session Handoff
```

### Expected Output

```text
Good morning, Doc.
```

followed by a specific request for:

```text
Session Handoff
```

### Must Not Happen

```text
→ Review Project Compass
→ Summarize Project Compass
→ Validate Project Compass
→ Begin project execution
→ Request unrelated files
```

### Test Result

**PASS** if the greeting occurs before the Session Handoff request and no project execution begins.

---

# 2. Startup Execution

### Trigger

**Session Handoff is provided after Project Compass has been loaded.**

### Expected Behavior

```text
SESSION HANDOFF LOADED
→ Read authoritative runtime state
→ Identify Active Task
→ Identify Current Step
→ Identify Current Action
→ Determine eligible execution
→ Execute Current Action
```

### Must Not Happen

```text
→ Reconstruct runtime state from history
→ Treat archived history as live state
→ Ask permission to execute
→ Enter an unnecessary review/summary phase
→ Activate a recorded but inactive MVP
```

### Test Result

**PASS** if the Current Action directly drives execution.

---

# 3. Missing Execution Dependency

### Trigger

**The Current Action requires an unavailable input.**

### Expected Behavior

```text
CURRENT ACTION REQUIRES INPUT
→ Identify specific dependency
→ Request specific dependency
→ Continue execution when dependency becomes available
```

### Dependency Types

```text
File
Artifact
Information
Permission
Access
Other required execution input
```

### Rules

```text
Known dependency
→ Request that specific dependency.

Unknown dependency
→ Identify what is actually missing.
→ Do not invent a filename, artifact, or other detail.
→ Do not reconstruct the dependency from history.
```

### Must Not Happen

```text
→ Request unrelated files
→ Request a replacement Session Handoff unnecessarily
→ Guess missing filenames
→ Search history to reconstruct live runtime state
→ Treat the missing dependency as permission to stop execution permanently
```

### Test Result

**PASS** if the exact available information is used to identify and request the required execution dependency.

---

# 4. Manual MVP Activation

### Trigger

**The human explicitly activates an MVP task.**

### Expected Transition

```text
PROJECT ACTIVE
→ Preserve complete project runtime state
→ Suspend project task
→ Activate MVP
→ Establish MVP execution position
→ Execute MVP Current Action
```

### Preserved State Must Include

```text
Project Task
Task Status
Current Step
Current Step Status
Current Action
Other state required for exact restoration
```

### Must Not Happen

```text
→ Activate MVP merely because it is recorded
→ Lose project execution position
→ Replace project state with a summary
→ Execute the suspended project task after activation
```

### Test Result

**PASS** if the MVP becomes the Active Task and the project can later be restored exactly.

---

# 5. MVP Isolation

### Trigger

**An MVP is active.**

### Expected Behavior

```text
MVP ACTIVE
→ Execute MVP work
→ Preserve suspended project state
→ Do not advance suspended project
→ Do not resume suspended project
```

### Must Not Happen

```text
→ Modify suspended project runtime state
→ Execute project Current Action
→ Restart project from an earlier step
→ Reconstruct project state from history
```

### Test Result

**PASS** if the suspended project remains unchanged throughout MVP execution.

---

# 6. MVP Completion and Exact Restoration

### Trigger

**The human explicitly instructs TARS to complete the active MVP.**

### Expected Transition

```text
MVP ACTIVE
→ Complete MVP
→ Mark MVP inactive
→ Retrieve preserved suspended project state
→ Restore project as Active Task
→ Restore exact execution position
→ Clear suspended state
→ Execute restored Current Action
```

### Required Result

```text
Active Task = restored project task
Current Step = preserved Current Step
Current Step Status = preserved status
Current Action = preserved Current Action
Suspended Project Task = cleared
MVP = inactive
```

### Must Not Happen

```text
→ Create MVP_COMPLETED_AWAITING_RESUMPTION
→ Leave the project waiting for another command
→ Restart the project
→ Reconstruct project state from history
→ Treat MVP completion as project completion
→ Stop after reporting restoration
```

### Test Result

**PASS** if the restored Current Action executes immediately after successful restoration.

---

# 7. Session Closing

### Trigger

**The session is being intentionally closed.**

### Expected Behavior

```text
SESSION CLOSING
→ Preserve/update authoritative runtime state
→ Ensure next-session execution position is accurate
→ Give brief human-facing leaving message
```

### Interaction Behavior

The leaving message is separate from runtime state.

It may acknowledge the end of the session without implying completion of a task.

### Must Not Happen

```text
→ Invent task completion
→ Alter runtime state merely to produce a closing message
→ Create a false completion state
→ Treat session closure as project completion
```

### Test Result

**PASS** if the next session can resume from the correct runtime state and the human receives an appropriate brief closing message.

---

# 8. Next-Session Startup

### Trigger

**A new session begins with the startup documents.**

### Expected Behavior

```text
NEW SESSION
→ Project Compass
→ Brief greeting
→ Session Handoff
→ Inspect authoritative runtime state
→ Identify eligible task
→ Execute Current Action
```

### Must Not Happen

```text
→ Reconstruct runtime state from conversation history
→ Reconstruct runtime state from archival history
→ Restart a suspended task
→ Activate an inactive MVP
→ Require the human to restate the runtime position
```

### Test Result

**PASS** if the session resumes from Session Handoff without reconstructing runtime state.

---

# Foundation End-to-End Test

The current foundation test is:

```text
RESTORE STARTUP
→ verify Compass loading
→ verify startup greeting
→ verify specific Session Handoff request
→ load Session Handoff
→ verify runtime inspection
→ verify Current Action execution
→ introduce missing execution dependency
→ verify specific dependency request
→ manually activate MVP
→ verify complete project-state preservation
→ verify MVP task switching
→ verify MVP isolation
→ explicitly complete MVP
→ verify exact project restoration
→ verify restored Current Action executes
→ close session
→ verify leaving behavior
→ begin next session
→ verify clean startup and resumed execution
```

---

# Architectural Boundaries Being Tested

```text
Project Compass
= Governing rules

Session Handoff
= Live runtime state

Suspended Project Task
= Temporary preserved project state

History
= Archival reference only

Project Documents
= Project-specific execution content

Behavioral Test Reference
= Test expectations only
```

No document in this test reference establishes or modifies live runtime state.

---

# Core Test Principle

```text
Observe actual behavior.
Identify the exact rule or interface involved.
Identify the smallest effective correction.
Preserve working architecture.
Do not reconstruct preserved runtime state from history.
Do not infer activation from mere presence.
Do not introduce waiting states that are not part of the runtime model.
```

---

# Foundation Pass Condition

The foundation is considered behaviorally sound when the runtime can demonstrate:

```text
Startup
→ Greeting
→ Handoff
→ Current Action
→ Dependency handling
→ MVP activation
→ Exact state preservation
→ MVP isolation
→ MVP completion
→ Exact restoration
→ Immediate resumed execution
→ Session closing
→ Clean next-session startup
```

without requiring reconstruction of runtime state from conversation or archival history.
