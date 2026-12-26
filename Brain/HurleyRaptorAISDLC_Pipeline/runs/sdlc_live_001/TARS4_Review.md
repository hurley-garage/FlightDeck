# TARS4 Review

## Review Target

- **Idea ID:** `IDEA-001`
- **Type:** Change
- **Title:** Add `run_id` tag to status bar display
- **Status:** `READY_FOR_STAGE_1`
- **Reviewer:** TARS4
- **Active role:** Reviewer/Worker

## Initial Assessment

The proposed change is a focused UI/status-display enhancement: expose the active `run_id` in the status bar. The request is sufficiently clear for Stage 1 planning, but implementation details are not yet specified.

## Scope

The implementation should determine:

1. The authoritative source of the active `run_id`.
2. The status-bar component or display surface that should show it.
3. The required formatting, such as `run_id: <value>`.
4. Behavior when no `run_id` is available.
5. Whether the value must update when the active run changes.
6. Whether tests or documentation require updates.

## Constraints and Gates

- Do **not** edit C# or XAML files during this review.
- Any future C# or XAML modification requires RLH approval and the `WAITING_FOR_RLH_TEST` gate.
- This review does not authorize implementation.
- The manager owns queue and status-report updates.
- Use forward-slash paths in all repository references.
- Check line endings before any future commit.

## Risks and Questions

- The displayed value could become stale if the status bar is not notified when the active run changes.
- A missing or malformed `run_id` needs a defined fallback.
- The display should avoid exposing unrelated internal metadata.
- Existing status-bar layout and readability must remain intact.
- Relative documentation or image/attachment paths must be checked if documentation is changed.

## Recommendation

Proceed to Stage 1 planning only after identifying the run-state source, status-bar ownership, update mechanism, fallback behavior, and required validation coverage. No source-file edits are approved by this review.
