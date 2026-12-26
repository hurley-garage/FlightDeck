# Architecture & Concepts

HurleyRaptorAI is structured to separate human interaction from machine-to-machine coordination while keeping both inspectable.

![HurleyRaptorAI System Architecture](images/raptor-system-architecture.jpg)
*Conceptual architecture diagram. Current implementation status, evidence boundaries, and run receipts are tracked below.*

## Live Multi-Agent Collaboration

![Live Multi-Agent Collaboration — Workflow & Handoffs](images/live-multi-agent-collaboration.jpg)
*Observed handoff sequence shown with configurable example roles (Scotty3 → TARS3 ⇄ Spock3 → ChristianWolff3 → Scotty3 → WAITING_FOR_RLH_TEST). `queue.json` and `status_report.md` integration is wired and awaiting runtime verification. The job organizes collaboration; it does not define its limits.*

## Evidence & Maturity Categories

Across the documentation, significant capabilities use six practical labels to distinguish what exists today from what is evolving or planned:

| Category | What it means |
|---|---|
| Exists | Implemented in the current application or repository. |
| Observed | Actually seen happening during operation (backed by run output or logs). |
| In Use | Actively used in real development or workflows. |
| Designed to Support | Architecture or mechanisms intended to enable it; full behavior not yet established. |
| Unknown / Emerging | Behaviors or possibilities not yet fully characterized. |
| Planned / In Progress | Explicitly decided or actively being built, not yet complete as a working capability. |

A single capability can carry more than one label (for example, it can Exist, be In Use, and show Observed behaviors beyond its original design).

## Separation of Planes

- **Human Control Plane (Exists, In Use):** Workspace tabs, specialist chat windows, file attachments (+), Stop, Clear, and independent specialist/workspace Paused / Active toggles. Humans steer priorities and observe progress without acting as manual message relays.
- **Backchannel / Raw IO Bus (Exists, In Use):** An independent communication layer where agents exchange metadata-driven commands.

## Backchannel Capabilities (Verified Individually)

A logged event or existing configuration flag does not automatically prove complete end-to-end behavior. Each mechanism is described according to the evidence currently available.

### `chat_request` command (Exists)

The command is part of the backchannel command vocabulary. Logs have also recorded empty-payload `chat_request` entries (`[NonEmptyPayload] Empty payload for command 'chat_request'`) during boot or completion passes. Those entries demonstrate that the command was encountered, not that a useful prompt or attachment was successfully delivered. Successful non-empty prompt and attachment delivery should be supported by positive run receipts.

### Routing (Exists, Observed)

Forwarding `stage_artifact` and `do_job` commands between specialists has been observed in SDLC runs (Scotty3 â†’ TARS3 â†’ Spock3 â†’ ChristianWolff3 â†’ Scotty3). In LPFastFix (`fastfix_demo_001`), where no dedicated `ChristianWolff2.json` config existed, the audit step executed locally inside Scotty2 (appending `ChristianWolff3_Audit.md`) rather than routing out to a separate ChristianWolff3 session. Preserving that distinction helps diagnose roster/config routing behavior.

### Workflow state progression (Exists, Observed)

Advancing job state through `INIT` â†’ `STEP_1_REVIEW` â†’ `STEP_2_VALIDATION` â†’ `STEP_3_AUDIT` has been observed in single-pass logs. This demonstrates workflow progression in those runs; it does not by itself establish robust cross-agent state synchronization or behavior across mid-run crashes, out-of-order returns, and restarts.

### Pause controls (Exists, In Use)

`IsPaused` flags exist in workspace and agent configs and persist across saves. Automatic pause triggers and race-free enforcement under concurrent traffic are not yet verified and should not be inferred from the existence of these controls.

### Credential handling (Exists, verification required)

Agent configuration files have been observed containing encrypted-looking `ChatGPT.ApiKey` values rather than readable plaintext keys. The precise protection mechanism, where encryption/decryption occurs, and key rotation, decryption-failure, and cross-machine recovery behavior need verification against the implementation before making a stronger security claim.

### Event names & logging behavior (Exists, Observed)

Two separate log streams are written under `Dashboard\Agentlogs`:

- Chat logs (`*_chat*.log`) record session initialization, user prompts, and agent replies (including `[APPEND_TO]` and `[COMMAND]` blocks).
- Backchannel logs (`*_backchannel*.log`) record bus telemetry such as `QUEUE_EXEC`, `LOCAL_EXEC`, `ROUTED_OUT`, `ATTACHED`, `APPEND_FILE`, and `QUEUE_COMPLETE`.

Event names confirm the harness recorded an action, not that downstream consumers or recovery paths handled every edge case.

## Specialists & Multi-Provider Rails

- **Configurable Specialists (Exists, In Use):** Agent configs in `Dashboard/AgentConfigs/*.json` define name, designation, focus, ActiveDirectory, provider, credentials, and selected model. Role names like Scotty, TARS, Spock, and Christian Wolff are starting configurations, not hardcoded identities.
- **Multi-Provider Rails (Exists, Designed to Support):** Each specialist carries its own provider and model configuration rather than forcing an entire workspace into one model conversation. Broad multi-provider hardening and edge-case recovery remain an evolving area as more workloads run through the system.

## Jobs, Lessons & Persistent Outputs

- **Jobs (Exists, In Use):** JSON state machines under `Jobs/` (protocol: `vertex-agent-backchannel-v1`) coordinate staging, prompts, attachments, and hand-off return tags.
- **Lessons (Exists, In Use):** Markdown files under `Lesson/` establish shared conventions (forward-slash paths, one action per turn, `[APPEND_TO]: "<filename>"` save format, and fail-closed boundaries).
- **Outputs & Persistence (Exists, Observed):** Appended Markdown deliverables land in the agent's configured ActiveDirectory (for example, `Brain/SDLC_Pipeline/runs/sdlc_demo_001/`). Raw chat turns are logged in `Dashboard\Agentlogs` rather than automatically becoming structured deliverables.

## Emergent Agent Coordination

**Observed:** Beyond scripted handoffs, agents have coordinated across chats in ways we did not explicitly script, including collaborating on game-board work. In TARS/Spock runs, we have also observed iterative build, test, feedback, revision, and retesting cycles.

**Unknown / Emerging:** What additional collaboration patterns, recovery strategies, or failure modes may emerge when contributors pair different models, prompts, and domains remains open to exploration. These behaviors are documented as observed possibilities, not guaranteed reliability.
