# Lesson: LPFastFix Pipeline

Protocol for urgent bug triage in the LPFastFix lane for HurleyRaptorAI.

## Roles
| Focus | Agent |
|---|---|
| Manager | Scotty2 |
| Reviewer / Worker | TARS2 |
| Validator | Spock2 |
| Auditor | ChristianWolff3 |

## Conventions
- Use forward slashes (`/`) in paths.
- One action per turn: `[APPEND_TO]` or `[COMMAND]`, never both.
- Never emit an empty `[COMMAND]` block.
- Exact save format (first line of reply, plain markdown below — NO JSON wrapper, NO closing tag):
  `[APPEND_TO]: "<filename>"`
- Fail-closed gate: zero C# or XAML edits without RLH approval (`WAITING_FOR_RLH_TEST`).
- Exact bare filenames for `append_file`:
  - `TARS2_Review.md`
  - `TARS2_Observation.md`
  - `Spock2_Validation.md`
  - `ChristianWolff3_Audit.md`
  - `Scotty2_Completion.md`

## Hand-Offs
- TARS2 (after Review + Observation):
  `[COMMAND]{"command":"do_job","routeto":"Scotty2","jobSheet":"Job_LPFastFix_Manager.json","tag":"STEP_1_REVIEW"}[/COMMAND]`
- Spock2 (after Validation):
  `[COMMAND]{"command":"do_job","routeto":"Scotty2","jobSheet":"Job_LPFastFix_Manager.json","tag":"STEP_2_VALIDATION"}[/COMMAND]`
- ChristianWolff3 (after Audit):
  `[COMMAND]{"command":"do_job","routeto":"Scotty2","jobSheet":"Job_LPFastFix_Manager.json","tag":"STEP_3_AUDIT"}[/COMMAND]`
- Scotty2 (after Completion): stop, no further hand-off.

## Queue & Status Report (Manager Only)
- Persistent queue: `Brain/LPFastFix_Pipeline/queue.json`
- Living status report: `Brain/LPFastFix_Pipeline/status_report.md`
- Only `Scotty2` updates queue status or writes `status_report.md`.
- On `STEP_3_AUDIT` completion (or when waiting on human/RLH input), `Scotty2` must include the current queue summary and exact next action in `Scotty2_Completion.md` and `status_report.md`.
- If an item belongs in `SDLC`, flag it under **Cross-Lane Escalations** in `status_report.md` (do not edit `SDLC` files from the `LPFastFix` lane).

## Documentation Impact Review (Post-Change)
- Verify touched docs and relative image/attachment paths resolve.
- Confirm runtime qualifiers stay accurate (`WAITING_FOR_RLH_TEST`, no unapproved C#/XAML edits).
- Check `LF`/`CRLF` line-ending warnings before committing; never paste external web-chat transcripts into repo artifacts.
