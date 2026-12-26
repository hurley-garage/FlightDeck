# Lesson: HurleyRaptorAISDLC Pipeline

Protocol for SDLC feature/change runs in HurleyRaptorAI.

## Roles
| Focus | Agent |
|---|---|
| Manager | Scotty4 |
| Reviewer / Worker | TARS4 |
| Validator | Spock4 |
| Auditor | ChristianWolff4 |

## Conventions
- Use forward slashes (`/`) in paths.
- One action per turn: `[APPEND_TO]` or `[COMMAND]`, never both.
- Never emit an empty `[COMMAND]` block.
- Exact save format (first line of reply, plain markdown below — NO JSON wrapper, NO closing tag):
  `[APPEND_TO]: "<filename>"`
- Fail-closed gate: zero C# or XAML edits without RLH approval (`WAITING_FOR_RLH_TEST`).
- Exact bare filenames for `append_file`:
  - `TARS4_Review.md`
  - `TARS4_Observation.md`
  - `Spock4_Validation.md`
  - `ChristianWolff4_Audit.md`
  - `Scotty4_Completion.md`

## Hand-Offs
- TARS4 (after Review + Observation):
  `[COMMAND]{"command":"do_job","routeto":"Scotty4","jobSheet":"Job_HurleyRaptorAISDLC_Manager.json","tag":"STEP_1_REVIEW"}[/COMMAND]`
- Spock4 (after Validation):
  `[COMMAND]{"command":"do_job","routeto":"Scotty4","jobSheet":"Job_HurleyRaptorAISDLC_Manager.json","tag":"STEP_2_VALIDATION"}[/COMMAND]`
- ChristianWolff4 (after Audit):
  `[COMMAND]{"command":"do_job","routeto":"Scotty4","jobSheet":"Job_HurleyRaptorAISDLC_Manager.json","tag":"STEP_3_AUDIT"}[/COMMAND]`
- Scotty4 (after Completion): stop, no further hand-off.

## Queue & Status Report (Manager Only)
- Persistent queue: `Brain/HurleyRaptorAISDLC_Pipeline/queue.json`
- Living status report: `Brain/HurleyRaptorAISDLC_Pipeline/status_report.md`
- Only `Scotty4` updates queue status or writes `status_report.md`.
- On `STEP_3_AUDIT` completion (or when waiting on human/RLH input), `Scotty4` must include the current queue summary and exact next action in `Scotty4_Completion.md` and `status_report.md`.
- If an item belongs in `LPFastFix`, flag it under **Cross-Lane Escalations** in `status_report.md` (do not edit `LPFastFix` files from the SDLC lane).

## Documentation Impact Review (Post-Change)
- Verify touched docs and relative image/attachment paths resolve.
- Confirm runtime qualifiers stay accurate (`WAITING_FOR_RLH_TEST`, no unapproved C#/XAML edits).
- Check `LF`/`CRLF` line-ending warnings before committing; never paste external web-chat transcripts into repo artifacts.
