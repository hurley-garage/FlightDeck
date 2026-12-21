# Backchannel JSON Command Reference
## Dashboard / LP Base Code
### Protocol Reference — Current Implementation

**Status:** Reference document for development work  
**Source:** `LPBaseCodeAndArtifacts_history_reset.zip` supplied for this project  
**Purpose:** Define the JSON commands currently supported by the Dashboard backchannel, their processing behavior, attachment/file behavior, and examples for future development.

> **Important:** This document describes the current implementation as found in the supplied source. It is not a proposal for a new protocol. `tell_agent` and the former `to` routing field are no longer part of the protocol. `routeto` is the universal routing modifier.

---

# 1. Architecture at a Glance

The current backchannel is a lightweight inter-agent transport/router.

Its core architectural rule is:

> The backchannel routes explicit commands between live agents. It does not own workflow state. The Manager/Scotty decides what command comes next.

The main pieces are:

- `AgentBackchannel.cs`
  - Per-agent FIFO queue.
  - Executes incoming commands.
  - Owns command-specific execution for chat, identity, artifact context, and generic command prompts.
  - Carries `AttachmentItem` objects alongside JSON messages.
- `AgentBackchannelMessageProcessor.cs`
  - Finds target agents.
  - Builds the protocol envelope.
  - Routes commands.
  - Parses AI responses for returned JSON commands.
  - Handles file/path resolution for commands that reference local files.
  - Provides transport-level duplicate-message protection.
- `MainAgent.cs`
  - Supplies the actual AI chat execution path.
  - Backchannel chat uses the same `SendMessageAsync()` conversation path as normal UI chat.

The backchannel therefore has two distinct layers:

1. **JSON command data**
2. **Optional file attachments carried alongside the JSON**

A file is not normally encoded as base64 inside the command JSON. The implementation uses `AttachmentItem` objects and passes them separately through the backchannel.

---

# 2. Standard Routed Envelope

When the `AgentBackchannelMessageProcessor` routes a command, it creates an envelope like this:

```json
{
  "protocol": "vertex-agent-backchannel-v1",
  "messageId": "unique-message-id",
  "correlationId": "job-or-conversation-id",
  "command": "COMMAND_NAME",
  "from": "AI-1",
  "routeto": "AI-2",
  "payload": {
    "command-specific": "data"
  }
}
```

## Envelope fields

### `protocol`

Current protocol identifier:

```text
vertex-agent-backchannel-v1
```

### `messageId`

Unique identity of one command message.

It is used for **transport-level idempotency**. If the same `messageId` is seen again, the processor can skip it.

This does **not** mean that the workflow itself has been completed or rejected.

### `correlationId`

Groups related messages into the same conversation/job/workflow.

Multiple different commands may intentionally share the same correlation ID.

### `command`

The command being requested.

Examples:

```text
message
chat
chat_request
do_job
request_file
put_file
put_batch
send_file
job_done
ack
```

### `from`

The sending agent.

### `routeto`

The routing target or selector for the command.

This is the universal routing modifier for routed commands. It may be a single agent designation, an array of designations, `all`, or `focus:<value>`.

### `payload`

Command-specific data.

---

# 3. Universal Routing Modifier — `routeto`

`routeto` is the only agent-routing field in the backchannel command protocol. It replaces the former `to` field.

Routing is a modifier on the command itself:

- `command` = what to do
- `routeto` = who should receive it
- `payload` = command-specific data

## Single agent

```json
{
  "command": "message",
  "routeto": "AI-2",
  "payload": {
    "text": "Please review this."
  }
}
```

## Multiple agents

```json
{
  "command": "message",
  "routeto": ["AI-2", "AI-3"],
  "payload": {
    "text": "Please review this."
  }
}
```

## All other agents

```json
{
  "command": "message",
  "routeto": "all",
  "payload": {
    "text": "The experiment has been restarted."
  }
}
```

The sender is excluded from `all` routing.

## Focus selector

```json
{
  "command": "message",
  "routeto": "focus:Research",
  "payload": {
    "text": "Please review the research results."
  }
}
```

`focus:<value>` routes to registered agents whose configured focus exactly matches the supplied value, case-insensitively. The sender is excluded.

An array may contain designations and selectors. Duplicate targets are removed.

`routeto` is used on any command that needs routing; it is not a separate command or wrapper. Routing metadata belongs at the command level, not inside `payload`.

The processor converts the selected route into the internal delivery target when placing the command on the target FIFO. Agents should emit `routeto` and should not emit the former `to` field.

---

# 4. How Commands Are Accepted

The response processor can parse:

## One command object

```json
{
  "command": "message",
  "routeto": "AI-2",
  "payload": {
    "text": "Please review this."
  }
}
```

## Multiple command objects

```json
[
  {
    "command": "send_file",
    "routeto": "AI-1",
    "payload": {
      "file": "review.md"
    }
  },
  {
    "command": "job_done",
    "routeto": "AI-1",
    "payload": {
      "status": "complete"
    }
  }
]
```

The processor routes each command independently.

---

# 5. Command Inventory

## Current recognized command set

| Command | Purpose | AI execution | File/attachment support |
|---|---|---:|---:|
| `identify` | Establish agent identity/context | Yes | No |
| `artifact_context` | Establish current artifact context | Yes | Yes |
| `chat` | One-way conversational request | Yes | **Yes** |
| `chat_request` | Conversational request whose response is returned to router | Yes | **Yes** |
| `message` | General inter-agent message | Yes | Generic |
| `do_job` | Explicitly request work | Yes | Generic / attachments available |
| `request_file` | Request an artifact/file | Yes | File workflow |
| `put_file` | Transfer one file | Yes | **Yes** |
| `put_batch` | Transfer multiple files | Yes | **Yes** |
| `send_file` | Send a completed deliverable | Yes | **Yes** |
| `job_done` | Report job completion | Yes | Generic |
| `ack` | Acknowledge receipt | Yes | Generic |
| `batch` | Sequentially execute multiple commands | Transport | Attachments can accompany batch |

---

# 6. `identify`

## Purpose

Initializes an agent with its identity and role information.

This command is automatically generated during backchannel startup.

## Example

```json
{
  "command": "identify",
  "agent": {
    "designation": "AI-2",
    "name": "Scotty",
    "focus": "Engineering",
    "team": "Engineering",
    "activeDirectory": "Engineering"
  }
}
```

## Processing

1. The agent starts its backchannel.
2. Startup code creates an `identify` command.
3. The identity information is converted into an internal AI prompt.
4. The target AI receives the identity prompt.
5. The response is recorded as a backchannel response.

The current implementation maps the identity into a prompt containing:

```text
ActiveRole: AI-2
AgentName: Scotty
Focus: Engineering
```

## Intended use

Startup/context initialization.

It is not currently intended to be a general workflow command.

---

# 7. `artifact_context`

## Purpose

Establishes an attached file as the agent's current working artifact.

## Example

```json
{
  "command": "artifact_context",
  "artifact": {
    "name": "experiment-results.md",
    "mimeType": "text/markdown"
  }
}
```

The actual artifact file is carried separately as an attachment.

## Processing

1. The sender identifies the current artifact.
2. The artifact is converted into an `AttachmentItem`.
3. The JSON command describes the artifact.
4. The actual file is attached to the work item.
5. The receiving backchannel creates an internal prompt telling the AI to treat the file as its current working artifact.
6. The AI receives both the prompt and attachment.
7. The AI processes the artifact.
8. The response is recorded.

## Important

The command does not mean "copy this file to the other agent's sandbox."

It means "use this attached file as current AI conversation context."

---

# 8. `chat`

## Purpose

Send a normal conversational request to another agent.

`chat` uses the target agent's normal AI conversation path.

## Basic JSON

```json
{
  "command": "chat",
  "routeto": "AI-2",
  "payload": {
    "message": "What do you think about this approach?"
  }
}
```

## Accepted message fields

The implementation accepts these alternatives, in this order:

1. `payload.message`
2. `payload.text`
3. `payload.prompt`

So all of these are valid:

```json
{
  "command": "chat",
  "routeto": "AI-2",
  "payload": {
    "message": "Review this."
  }
}
```

```json
{
  "command": "chat",
  "routeto": "AI-2",
  "payload": {
    "text": "Review this."
  }
}
```

```json
{
  "command": "chat",
  "routeto": "AI-2",
  "payload": {
    "prompt": "Review this."
  }
}
```

The implementation also checks the same three fields at the command's top level for compatibility.

---

## `chat` attachments — IMPORTANT

**Yes. `chat` supports attachments and files.**

This is part of the current implementation and should be considered part of the protocol.

Attachments can be supplied through the backchannel transport as actual `AttachmentItem` objects.

They can also be identified in JSON by file paths.

### JSON attachment form

```json
{
  "command": "chat",
  "routeto": "AI-2",
  "payload": {
    "message": "Review these files.",
    "attachments": [
      "input/design.md",
      "input/results.csv"
    ]
  }
}
```

The implementation also accepts:

```json
{
  "command": "chat",
  "routeto": "AI-2",
  "payload": {
    "message": "Review these files.",
    "files": [
      "input/design.md",
      "input/results.csv"
    ]
  }
}
```

It also checks top-level `attachments` and `files` arrays.

### Important transport detail

When the `AgentBackchannelMessageProcessor` is already holding actual `AttachmentItem` objects for the command, those attachments take precedence over path-based attachment discovery.

Conceptually:

```text
JSON command
     +
optional AttachmentItem list
     |
     v
target AgentBackchannel
     |
     v
MainAgent.SendMessageAsync(message, attachments)
     |
     v
normal AI service
```

Therefore, **attachments are not merely descriptive JSON metadata**. They are actually passed into the AI service.

---

## `chat` processing

1. Router identifies target.
2. Command is placed in target FIFO.
3. Target extracts `message`, `text`, or `prompt`.
4. Target determines effective attachments.
5. Target sends the message and attachments through `MainAgent.SendMessageAsync()`.
6. This uses the same AI conversation path as normal UI chat.
7. The AI response is recorded.
8. For `chat`, the response is reported as `chat-complete`.
9. The response is **not automatically routed back through the command processor**.

### Use `chat` when

The sender wants:

> "Ask this agent something and let the conversation end there."

---

# 9. `chat_request`

## Purpose

Same basic conversational request as `chat`, but the AI response is returned to the backchannel response processor.

## Example

```json
{
  "command": "chat_request",
  "routeto": "AI-2",
  "payload": {
    "message": "Analyze this proposal and tell me whether you recommend proceeding.",
    "attachments": [
      "proposal.md"
    ]
  }
}
```

## Attachments

`chat_request` has the same attachment/file behavior as `chat`.

Supported JSON locations include:

```text
attachments[]
files[]
```

at either the command level or inside `payload`.

Actual `AttachmentItem` objects can also be supplied by the transport.

---

## Processing

1. Target receives command.
2. Extracts message/text/prompt.
3. Resolves attachments.
4. Sends message + attachments through the normal AI conversation path.
5. Receives AI response.
6. Emits the response.
7. Raises `ResponseReceived`.
8. `AgentBackchannelMessageProcessor` parses the returned response.
9. If the response contains JSON commands with `routeto`, those commands are routed.

### Use `chat_request` when

The sender wants:

> "Ask this agent something, receive its answer, and potentially let that answer generate the next backchannel command."

---

# 10. `message`

## Purpose

General inter-agent communication.

## Example

```json
{
  "command": "message",
  "routeto": "AI-2",
  "payload": {
    "text": "The experiment has been restarted. Please use the new results."
  }
}
```

The convenience method in the router creates the payload as:

```json
{
  "text": "The experiment has been restarted."
}
```

## Processing

1. Router validates target.
2. Router creates the standard envelope.
3. Target FIFO receives it.
4. The command is converted into an internal control prompt.
5. Target AI processes the message.
6. The target is instructed to emit the next explicit JSON command if action is required, or acknowledge if no action is required.

## Intended use

Simple agent-to-agent communication.

---

# 11. `do_job`

## Purpose

Explicitly instruct another agent to perform a defined piece of work.

This is the primary work-execution command.

## Example

```json
{
  "command": "do_job",
  "routeto": "AI-2",
  "payload": {
    "job": "Review the supplied source files for architectural problems.",
    "input": "All attached source files",
    "output": "Create a complete architecture review.",
    "format": "Markdown"
  }
}
```

## Intended job contract

The receiving agent is instructed to:

1. Perform the requested job.
2. Follow the `JOB`, `INPUT`, `OUTPUT`, and `FORMAT` requirements.
3. If one output is requested, create the complete output.
4. If multiple outputs are requested, create every requested output.
5. Return one `send_file` command for each output.
6. Then return exactly one `job_done`.
7. For cumulative jobs, cover the complete supplied input set.
8. If it cannot directly create a local file, place the complete file contents in `send_file.content`.
9. If no output file is requested, return exactly one `job_done`.
10. Do not return ordinary prose as the completion report.

## Typical response

```json
[
  {
    "command": "send_file",
    "routeto": "AI-1",
    "payload": {
      "file": "architecture-review.md",
      "purpose": "Completed architecture review"
    }
  },
  {
    "command": "job_done",
    "routeto": "AI-1",
    "payload": {
      "status": "complete"
    }
  }
]
```

## Attachments

Because backchannel work items carry `AttachmentItem` collections, `do_job` can be accompanied by files.

Example:

```json
{
  "command": "do_job",
  "routeto": "AI-2",
  "payload": {
    "job": "Review all supplied files.",
    "input": "Attached files",
    "output": "review.md",
    "format": "Markdown",
    "attachments": [
      "src/MainAgent.cs",
      "src/AgentBackchannel.cs"
    ]
  }
}
```

The important distinction is that the actual transport may already have converted those paths into `AttachmentItem` objects before the target AI receives the job.

---

# 12. `request_file`

## Purpose

Request a file/artifact from another agent.

## Example

```json
{
  "command": "request_file",
  "routeto": "AI-2",
  "payload": {
    "file": "experiment-results.md",
    "reason": "I need the latest experiment results to complete the analysis."
  }
}
```

## Processing

1. Receiving agent identifies the requested file.
2. Receiving agent determines why it is needed.
3. Receiving agent emits a `put_file` command to the requester.
4. The requested file is transferred through the file-transfer mechanism.

Conceptual flow:

```text
AI-1
 |
 | request_file
 v
AI-2
 |
 | put_file
 v
AI-1
```

---

# 13. `put_file`

## Purpose

Transfer one file from the sending agent's sandbox to the receiving agent's sandbox.

This is an actual file transport operation.

## Basic example

```json
{
  "command": "put_file",
  "routeto": "AI-2",
  "payload": {
    "sourcePath": "output/review.md",
    "sandboxPath": "input/review.md"
  }
}
```

## Simplified example

```json
{
  "command": "put_file",
  "routeto": "AI-2",
  "payload": {
    "sourcePath": "review.md"
  }
}
```

## Processing

1. Find target agent.
2. Resolve source path relative to sender sandbox.
3. Verify source exists.
4. Determine target sandbox path.
5. Ensure target destination remains inside the target sandbox.
6. Copy the file.
7. Add transfer metadata such as:
   - `sandboxPath`
   - `fileName`
   - `sourceAgent`
8. Remove any inline `content` before forwarding the transferred command.
9. Attach the resulting file.
10. Target receives the file as an attachment.

---

# 14. `put_batch`

## Purpose

Transfer multiple files in one operation.

## Example

```json
{
  "command": "put_batch",
  "routeto": "AI-2",
  "payload": {
    "sandboxPath": "input",
    "files": [
      "results.md",
      "data.csv",
      "notes.txt"
    ]
  }
}
```

A file can also be represented with a source path object in the batch structure.

## Processing

1. Verify target agent.
2. Verify a non-empty files collection.
3. Resolve every source relative to sender sandbox.
4. Verify every file exists.
5. Copy each file to the target sandbox directory.
6. Build the copied-file list.
7. Attach the copied files.
8. Deliver the command to the target.

## Important

For `put_batch`, `sandboxPath` represents a destination **directory**, not a single filename.

---

# 15. `send_file`

## Purpose

Send a completed deliverable/artifact to another agent.

`send_file` is more deliverable-oriented than `put_file`.

It can use an existing file or supply content that can be materialized into a file.

## Existing-file example

```json
{
  "command": "send_file",
  "routeto": "AI-1",
  "payload": {
    "file": "review.md",
    "purpose": "Completed architecture review"
  }
}
```

## With workspace promotion

```json
{
  "command": "send_file",
  "routeto": "AI-1",
  "payload": {
    "file": "review.md",
    "purpose": "Completed architecture review",
    "promotePath": "Experiments/Review/review.md"
  }
}
```

`promotePath` causes the sender's file to also be promoted/copied into the workspace at that relative location.

## Content-based form

If an agent cannot create a local file directly, it can supply complete file content:

```json
{
  "command": "send_file",
  "routeto": "AI-1",
  "payload": {
    "file": "review.md",
    "purpose": "Completed architecture review",
    "content": "# Architecture Review\n\nEverything looks good."
  }
}
```

The transport can materialize the supplied content into a relative sender-sandbox file and then transfer it.

## Processing

1. Determine the requested file.
2. If content is supplied and the file does not exist, materialize the content into a file.
3. Verify the resulting file exists.
4. Copy the file to the target sandbox.
5. Add transfer metadata.
6. Remove inline content before forwarding.
7. Attach the file.
8. Optionally promote the source file into the workspace.
9. Target receives the deliverable.

---

# 16. `job_done`

## Purpose

Report that a requested job has completed.

## Basic example

```json
{
  "command": "job_done",
  "routeto": "AI-1",
  "payload": {
    "status": "complete"
  }
}
```

## More informative example

```json
{
  "command": "job_done",
  "routeto": "AI-1",
  "payload": {
    "status": "complete",
    "summary": "Reviewed all three supplied source files.",
    "outputs": [
      "architecture-review.md",
      "observations.md"
    ]
  }
}
```

## Important architecture rule

`job_done` does **not** advance workflow state by itself.

The Manager/Scotty decides what happens next.

Therefore:

```text
job_done != workflow transition
```

It is a communication/reporting command.

---

# 17. `ack`

## Purpose

Acknowledge receipt of a command/message.

## Example

```json
{
  "command": "ack",
  "routeto": "AI-1",
  "payload": {
    "messageId": "abc123",
    "status": "received"
  }
}
```

## Important

An acknowledgement does not mean the job is complete.

```text
ack != job_done
ack != workflow completion
ack != approval
```

It simply communicates receipt.

---

# 18. `batch`

## Purpose

Execute multiple commands sequentially.

There are two batch forms supported by the current implementation.

## Explicit `batch` command

```json
{
  "command": "batch",
  "payload": [
    {
      "command": "message",
      "routeto": "AI-2",
      "payload": {
        "text": "First instruction."
      }
    },
    {
      "command": "do_job",
      "routeto": "AI-2",
      "payload": {
        "job": "Perform the requested analysis."
      }
    }
  ]
}
```

The target FIFO recognizes `command: "batch"` and sequentially executes each command in its payload array.

## Legacy batch envelope

The receiver also recognizes:

```json
{
  "batch": [
    {
      "command": "message",
      "routeto": "AI-2",
      "payload": {
        "text": "First instruction."
      }
    },
    {
      "command": "message",
      "routeto": "AI-2",
      "payload": {
        "text": "Second instruction."
      }
    }
  ]
}
```

## UI/routing array form

The AgentManager also accepts an array entered as routed JSON:

```json
[
  {
    "command": "message",
    "routeto": "AI-2",
    "payload": {
      "text": "First message."
    }
  },
  {
    "command": "message",
    "routeto": "AI-2",
    "payload": {
      "text": "Second message."
    }
  }
]
```

The manager sends the individual commands using a shared correlation ID.

---

# 19. Attachments and Files — Complete Rule Set

This is an important part of the protocol.

## A. Attachments can travel beside JSON

The backchannel work item contains:

```text
BackchannelMessage
+
IReadOnlyList<AttachmentItem>
```

Therefore a command can have JSON plus actual file attachments.

Conceptually:

```text
COMMAND JSON
     +
[AttachmentItem, AttachmentItem, ...]
```

---

## B. `chat` supports attachments

Example:

```json
{
  "command": "chat",
  "routeto": "AI-2",
  "payload": {
    "message": "Review these documents.",
    "attachments": [
      "docs/design.md",
      "docs/results.csv"
    ]
  }
}
```

The actual implementation resolves those files and sends them to the AI service.

---

## C. `chat_request` supports attachments

Example:

```json
{
  "command": "chat_request",
  "routeto": "AI-2",
  "payload": {
    "message": "Analyze these documents and return your recommendation.",
    "files": [
      "docs/design.md",
      "docs/results.csv"
    ]
  }
}
```

The files are supplied to the same normal AI conversation path.

---

## D. Attachment arrays can occur in two places

The current implementation checks:

```text
command.attachments
command.files
payload.attachments
payload.files
```

For path-based resolution.

---

## E. Other file commands accept paths

The routing layer also recognizes path fields including:

```text
sourcePath
filePath
file
path
attachments[]
files[]
```

These can be found at the command level or inside `payload`, depending on the command.

---

# 20. File Path Rules

Relative paths are resolved against the appropriate agent sandbox.

For example:

```json
{
  "command": "put_file",
  "routeto": "AI-2",
  "payload": {
    "sourcePath": "output/report.md"
  }
}
```

means, conceptually:

```text
sender sandbox/
    output/
        report.md
```

The implementation checks that transferred destinations do not escape the target agent sandbox.

Absolute paths can also be resolved, but future protocol usage should prefer sandbox-relative paths.

---

# 21. Response Routing

One of the most important behaviors is that an AI response can itself contain commands.

Example response:

```json
[
  {
    "command": "send_file",
    "routeto": "AI-1",
    "payload": {
      "file": "review.md"
    }
  },
  {
    "command": "job_done",
    "routeto": "AI-1",
    "payload": {
      "status": "complete"
    }
  }
]
```

The response processor:

1. Receives the AI response.
2. Attempts to parse it as JSON.
3. Accepts either one command object or an array.
4. Extracts `command`.
5. Extracts `routeto`.
6. Resolves any local attachment paths.
7. Checks `messageId` for transport-level duplicate processing.
8. Routes each command to the target.
9. Preserves the response correlation ID.

This is what allows an agent's response to become the next step in an inter-agent exchange.

---

# 22. Correlation IDs

A correlation ID should be thought of as:

> "Which conversation/job does this message belong to?"

Example:

```json
{
  "command": "do_job",
  "routeto": "AI-2",
  "correlationId": "job-20260903-001",
  "payload": {
    "job": "Review the files."
  }
}
```

The subsequent response can use:

```json
{
  "command": "job_done",
  "routeto": "AI-1",
  "correlationId": "job-20260903-001",
  "payload": {
    "status": "complete"
  }
}
```

Different messages can share the same correlation ID.

---

# 23. Message IDs and Duplicate Protection

`messageId` identifies an individual command message.

Example:

```json
{
  "messageId": "abc123",
  "command": "do_job",
  "routeto": "AI-2",
  "payload": {}
}
```

If the same message ID is received again, the processor can emit a diagnostic `duplicate-skip` event instead of processing the command again.

This is intentionally:

> Transport-level idempotency only.

It is not workflow state.

---

# 24. System/Diagnostic Events

These should **not** be treated as agent commands.

## `dispatch`

Records that the router dispatched a command.

## `duplicate-skip`

Records that a command with an already-processed message ID was skipped.

## `processor-error`

Records a routing/processing error.

## `api-chat`

Records that a backchannel chat request was sent into the AI API.

## `chat-complete`

Records completion of a one-way `chat`.

## `response`

Records a response that is being returned for response processing.

## `error`

Records an execution error.

These are implementation/diagnostic events, not part of the agent command vocabulary.

---

# 25. Recommended Command Selection

Use this decision table when designing future agent behavior.

| If you want to... | Use |
|---|---|
| Initialize an agent | `identify` |
| Give an agent its current artifact | `artifact_context` |
| Ask another agent a normal question | `chat` |
| Ask another agent and route/process its answer | `chat_request` |
| Send a simple inter-agent message | `message` |
| Tell an agent to perform explicit work | `do_job` |
| Ask another agent for a file | `request_file` |
| Transfer one file | `put_file` |
| Transfer several files | `put_batch` |
| Deliver a completed artifact | `send_file` |
| Report that work is complete | `job_done` |
| Confirm receipt | `ack` |
| Execute several commands sequentially | `batch` |

---

# 26. Canonical End-to-End Example

A coordinator asks an analyst to review three files.

## Step 1 — Send files

```json
{
  "command": "put_batch",
  "routeto": "AI-2",
  "correlationId": "review-001",
  "payload": {
    "sandboxPath": "input",
    "files": [
      "MainAgent.cs",
      "AgentBackchannel.cs",
      "AgentBackchannelMessageProcessor.cs"
    ]
  }
}
```

## Step 2 — Start job

```json
{
  "command": "do_job",
  "routeto": "AI-2",
  "correlationId": "review-001",
  "payload": {
    "job": "Review the supplied source files for backchannel architecture problems.",
    "input": "All files in input/",
    "output": "Create review.md",
    "format": "Markdown"
  }
}
```

## Step 3 — Analyst returns completed file

```json
{
  "command": "send_file",
  "routeto": "AI-1",
  "correlationId": "review-001",
  "payload": {
    "file": "review.md",
    "purpose": "Completed backchannel architecture review",
    "promotePath": "Reviews/review.md"
  }
}
```

## Step 4 — Analyst reports completion

```json
{
  "command": "job_done",
  "routeto": "AI-1",
  "correlationId": "review-001",
  "payload": {
    "status": "complete",
    "outputs": [
      "review.md"
    ]
  }
}
```

The coordinator/Manager then decides what happens next.

---

# 27. Protocol Principles for Future Development

These are the rules we should preserve when extending the backchannel:

1. **The router transports commands; it does not become a workflow engine.**
2. **The Manager/Scotty owns workflow decisions.**
3. **`messageId` provides transport-level duplicate protection.**
4. **`correlationId` groups related messages.**
5. **Files should travel through the existing attachment/file pipeline rather than creating a second file-transfer architecture.**
6. **`chat` and `chat_request` use the normal `MainAgent.SendMessageAsync()` path.**
7. **`chat` does not automatically route its response.**
8. **`chat_request` does return its response to the command processor.**
9. **`job_done` reports completion; it does not advance workflow state.**
10. **`ack` confirms receipt; it does not mean completion.**
11. **`routeto` is the universal routing modifier and replaces the former `to` routing field.**
12. **Do not silently redefine an existing command's behavior.**
13. **New protocol commands should have an explicit purpose and JSON schema before implementation.**
14. **Preserve the existing working transport and attachment mechanisms when adding protocol capabilities.**

---

# 28. Current Baseline

At the time this document was created, the supplied source supports the following agent command vocabulary:

```text
identify
artifact_context

chat
chat_request

message

do_job
request_file
put_file
put_batch
send_file
job_done
ack

batch
```

And the following diagnostic/transport event vocabulary:

```text
dispatch
duplicate-skip
processor-error
api-chat
chat-complete
response
error
```

This document should be treated as the **current protocol reference/baseline** for the next backchannel development task.

