# SDLC_V1_Standup — Contract Rules

Scope: Throwaway V1 single-agent standup (`SDLC-001`). Rules here are temporary handles for flushing hangnails before the V2 rewrite.

1. **Role-alias routing only:** Every `[COMMAND]` handoff must use a role alias (`"Worker"` or `"Doc"`), never a raw agent name or provider ID.
2. **One handoff block shape:** When handing off, end with one JSON `[COMMAND]` block:
   ```json
   [COMMAND]
   {"command":"chat_request","routeto":"Doc","payload":{"message":"<single-line summary>"}}
   [/COMMAND]
3. One state/log convention: Update runs/run_001/state.json directly for stage/hangnail changes. Do not mix [APPEND_TO]: plain-text logs with JSON append_file calls in V1.
4. No self-modification or memory promotion: Do not edit StrategyMemory files, add roles, or promote observations into permanent rules during V1.
5. Move first, interpret later: Back up or keep original wording before structural edits; record hangnails (blank_payload, board_miss, extra_chatter, route_mismatch) without patching the harness mid-run.
6. Hard stop on terminal/gate: On completion, blocker, or PROPOSED handoff to Doc, set terminal_reason (or stop condition) and emit no trailing [COMMAND] block.