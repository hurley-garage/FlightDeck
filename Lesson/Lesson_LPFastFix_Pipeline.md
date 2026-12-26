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
