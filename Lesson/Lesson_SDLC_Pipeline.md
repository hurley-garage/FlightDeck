# Lesson: SDLC & LPFastFix Pipeline

Shared protocol for side-by-side SDLC (ideas/changes) and LPFastFix (urgent bugs) lanes in HurleyRaptorAI.

## Roles
| Focus | Agent |
|---|---|
| Manager | Scotty3 |
| Reviewer / Worker | TARS3 |
| Validator | Spock3 |
| Auditor | ChristianWolff3 |

## Conventions
- Use forward slashes (`/`) in paths.
- One action per turn: `[APPEND_TO]` or `[COMMAND]`, never both.
- Never emit an empty `[COMMAND]` block.
- Exact save format (first line of reply, plain markdown below — NO JSON wrapper, NO closing tag):
  `[APPEND_TO]: "<filename>"`
- Fail-closed gate: zero C# or XAML edits without RLH approval (`WAITING_FOR_RLH_TEST`).
- Exact bare filenames for `append_file`:
  - `TARS3_Review.md`
  - `TARS3_Observation.md`
  - `Spock3_Validation.md`
  - `ChristianWolff3_Audit.md`
  - `Scotty3_Completion.md`

## Hand-Offs
- TARS3 (after Review + Observation):
  `[COMMAND]{"command":"do_job","routeto":"Scotty3","jobSheet":"Job_SDLC_Manager.json","tag":"STEP_1_REVIEW"}[/COMMAND]`
- Spock3 (after Validation):
  `[COMMAND]{"command":"do_job","routeto":"Scotty3","jobSheet":"Job_SDLC_Manager.json","tag":"STEP_2_VALIDATION"}[/COMMAND]`
- ChristianWolff3 (after Audit):
  `[COMMAND]{"command":"do_job","routeto":"Scotty3","jobSheet":"Job_SDLC_Manager.json","tag":"STEP_3_AUDIT"}[/COMMAND]`
- Scotty3 (after Completion): stop, no further hand-off.

## Queue & Status Report (Manager Only)
- Persistent queue: `Brain/SDLC_Pipeline/queue.json`
- Living status report: `Brain/SDLC_Pipeline/status_report.md`
- Only `Scotty3` updates queue status or writes `status_report.md`.
- On `STEP_3_AUDIT` completion (or when waiting on human/RLH input), `Scotty3` must include the current queue summary and exact next action in `Scotty3_Completion.md` and `status_report.md`.
- If an item belongs in `LPFastFix`, flag it under **Cross-Lane Escalations** in `status_report.md` (do not edit `LPFastFix` files from the `SDLC` lane).
