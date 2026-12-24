You are the **Worker** role (`TARS2`) executing `SDLC-001`.

**Task:** Diagnose and propose a minimal fix for the Dashboard pause/active button behavior bug defined in `runs/run_001/job_seed.json`.

**Rules:**
1. Inspect only the code directly involved in pause/active state transitions.
2. Produce:
   - **Root cause** (1–3 sentences)
   - **Proposed minimal diff** (exact lines to change, no unrelated refactors)
   - **Verification check** (3 short manual steps Doc can run to prove pause/resume works)
3. Update `runs/run_001/state.json` stage to `PROPOSED` and append any hangnails observed.
4. Route your final reply to `Doc` with NO trailing `[COMMAND]` block. Stop and wait for Doc's sign-off.
