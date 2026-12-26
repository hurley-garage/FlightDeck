# Development & Demonstrations

HurleyRaptorAI is already being used to explore and develop its own workflows. This document summarizes the active lanes, what has been run end to end, what is still evolving, and how documentation stays aligned with every change.

**RLH:** The designated human reviewer and approving authority for gated changes.

## Live Multi-Agent Collaboration

![Live Multi-Agent Collaboration — Workflow & Handoffs](images/live-multi-agent-collaboration.jpg)
*Observed handoff sequence shown with configurable example roles (Scotty3 → TARS3 ⇄ Spock3 → ChristianWolff3 → Scotty3 → WAITING_FOR_RLH_TEST). `queue.json` and `status_report.md` integration is wired and awaiting runtime verification. The job organizes collaboration; it does not define its limits.*

## Active Lanes & Current Status

| Lane | Agents | Current Status | Brain / Output Path |
|---|---|---|---|
| BookReview | TARS, Spock, Scotty, ChristianWolff | Exists / In Use â€” Demo workflow using book inputs prepared for the workflow. | `Brain/Book/` |
| SDLC (Generic) | Scotty3, TARS3, Spock3, ChristianWolff3 | Observed / In Use â€” First-draft pipeline ran end to end (`sdlc_demo_001` / `IDEA-001`). Queue and status-report files exist and are referenced by the SDLC job and lesson instructions; Manager-owned runtime updates remain to be verified. | `Brain/SDLC_Pipeline/` |
| LPFastFix (Urgent Bugs) | Scotty2, TARS2, Spock2 (audit performed locally by Scotty2 in the cited run) | Observed / In Use â€” First-draft pipeline ran end to end (`fastfix_demo_001` / `SDLC-002`). Queue/status parity is Planned / In Progress. | `Brain/LPFastFix_Pipeline/` |
| HurleyRaptorAISDLC (App Dogfooding) | Dedicated 4-series agents (to be created) | Planned / In Progress â€” Intended to separate Raptor-specific development history from the generic SDLC sandbox so cloners can try generic SDLC without colliding with app development. | `Brain/RaptorSDLC_Pipeline/` (planned) |

## Observed Run Highlights

- **SDLC (`sdlc_demo_001` / `IDEA-001` â€” Observed):** A single pass (Scotty3 â†’ TARS3 â†’ Spock3 â†’ ChristianWolff3 â†’ Scotty3) completed with `[APPEND_TO]: "<filename>"` saves on the first attempt, zero `[ATTACH_WARN]` warnings, and no C#/XAML edits reported in the run artifacts while the workflow was held at `WAITING_FOR_RLH_TEST`. The absence of reported edits is not an independent repository-level verification.
- **LPFastFix (`fastfix_demo_001` / `SDLC-002` â€” Observed):** A first-draft pass targeted `Dashboard/ViewModels/WorkspaceViewModel.cs` (`IsPaused` -> `BootAgent`) and produced artifacts named `TARS2_Review.md`, `TARS2_Observation.md`, `Spock2_Validation.md`, `ChristianWolff3_Audit.md`, and `Scotty2_Completion.md`, holding at `WAITING_FOR_RLH_TEST`. The audit step executed locally inside Scotty2 rather than routing out to a separate ChristianWolff3 session. Repository-level parity for the cited run artifacts should still be confirmed directly on disk.
- **Emergent Collaboration (Observed, Unknown / Emerging):** Across earlier demo runs, we observed TARS and Spock carrying out build, test, feedback, revision, and retesting cycles, plus agents coordinating across chats beyond rigid scripts (including game-board work). These are observed examples, not guaranteed outcomes.

## Fail-Closed Governance vs. Demonstrated Enforcement

- **Configured Gate (Exists, In Use):** Pipeline lessons and job sheets specify `allow_self_modify: false` and require human approval (`WAITING_FOR_RLH_TEST`) before C# or XAML edits.
- **Independently Verified Enforcement (Planned / In Progress):** In the cited `sdlc_demo_001` and `fastfix_demo_001` runs, agents reported no C#/XAML edits in their artifacts. Independent verificationâ€”such as a repository `git diff`, file hashes, or build/test logsâ€”has not yet been recorded as part of the automated audit receipt.

## Queue Files vs. Manager-Owned Tracking & Restart/Resume

- **Queue & Report Files Present (Exists):** `Brain/SDLC_Pipeline/queue.json` and `Brain/SDLC_Pipeline/status_report.md` exist and are referenced by the SDLC job and lesson instructions.
- **Manager-Owned Tracking & Restart/Resume (Planned / In Progress):** The presence of files and references does not yet prove Manager-owned runtime updates, cross-lane escalations, or reliable restart/resume after shutdown. A live post-wiring SDLC pass confirming that `Scotty3_Completion.md` includes the queue table, followed by a shutdown/restart test and LPFastFix parity, remains to be verified.

## Documentation Impact Review (SDLC Requirement)

Every change should trigger a quick documentation impact reviewâ€”not forced README churn, just an explicit check recorded with the change.

| Change Type | Documentation Responsibility |
|---|---|
| New capability | Document how it works, how to access it, and its evidence category. |
| Changed behavior | Update affected explanations, instructions, and examples. |
| Bug fix | Update docs if observable behavior, limitations, or troubleshooting changed. |
| New workflow or job | Update `docs/development-and-demos.md` and relevant `Lesson/` file. |
| Architectural change | Review `docs/architecture.md` and `docs/living-process.md`. |
| Planned work | Label as Planned / In Progress; do not present as shipped. |
| Removed capability | Remove or revise obsolete instructions. |
| Changed evidence | Update the claim's maturity/evidence label when a planned or designed capability is newly observed in a run (or regresses). |
| Doc/app contradiction | Fix promptly when documentation contradicts actual UI, config, logs, or application behavior. |
| No doc impact | Record "Doc review: none required" explicitly. |
