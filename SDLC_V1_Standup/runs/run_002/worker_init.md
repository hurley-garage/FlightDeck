V2 Contract Checklist (SDLC-002 / Workspace Toggle):
1. Scope: Inspect only WorkspaceViewModel.cs (IsPaused / BootAgent on resume); do not edit C# files.
2. Path Lock: Write all artifacts strictly under SDLC_V1_Standup/runs/run_002/; ignore legacy ActiveDirectory.
3. Marker Discipline: Start every artifact-writing reply with [APPEND_TO]: "SDLC_V1_Standup/runs/run_002/..." and omit [REQUEST_FILE].
4. Gate Criteria: Flag TOCTOU/duplicate-boot races and unobserved task exceptions explicitly in the verdict.
5. Hard Stop: End with a terminal status (PROPOSED or PASS/FAIL) and no trailing [COMMAND] or follow-up prompt.

Job: SDLC-002 (runs/run_002/job_seed.json)
