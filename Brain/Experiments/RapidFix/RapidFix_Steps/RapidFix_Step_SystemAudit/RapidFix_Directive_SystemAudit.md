# SYSTEM AUDIT & DIAGNOSTIC DIRECTIVE
**TARGET:** AI-6 Jarvis  
**PRIORITY:** CRITICAL / STOP ALL PIPELINE EXECUTION  
**AUTHORITY:** Human Operator / Operations  

---

## CONTEXT & FAILURE RECOVERY
We have experienced a critical systemic breakdown. Web-chat sessions were treated as persistent state, leading to complete data and lesson loss when threads were recycled. Operations were declared "PASSED" and "WRITTEN TO DISK" when files were never created at `C:\Users\Charlie Hurley\Documents\TARSV0.9\`. We are pausing all execution to establish a disk-first, fully verified, and documented workflow.

## YOUR TASK
Execute a full diagnostic and local environment audit. Analyze where you currently stand, compare it against our current state, identify what was lost, and construct a protocol to fix this permanently.

---

### PHASE 1: LOCAL ENVIRONMENT & DISK DISCOVERY
1. Query and map the physical files in:
   - `C:\Users\Charlie Hurley\Documents\TARSV0.9\`
   - `.\Experiments\RapidFix\RapidFix_Steps\`
   - `.\State\Handoffs\` and `.\State\Handoffs\AILaunchers\`
2. Compare what actually exists on physical disk against what was claimed as completed in recent chat threads (`SpinUpScotty`, `CodeVerification`, `ForensicAudit`).
3. Report every single missing file, folder, and observation log.

---

### PHASE 2: GAP ANALYSIS & LESSON RECONSTRUCTION
1. Identify all stale paths, incorrect assumptions, or manual copy-paste instructions in existing scripts and handoff templates.
2. Outline every operational lesson, collaboration rule, and process adjustment from today that was lost due to unpersisted web-chat state.
3. Draft a recovery plan to reconstruct these missing lessons into a permanent local file:
   `.\Lessons\Session_Lessons_2026_08_21.md`

---

### PHASE 3: DISK-FIRST PERSISTENCE PROTOCOL DESIGN
1. Propose an absolute rule set for local agent execution:
   - Define why "Status: COMPLETED" or "WRITTEN TO DISK" can NEVER be output unless a local physical file is verified via local script execution.
   - Design a mechanism (using local Python / shell scripts) to ensure outputs write directly to local disk without requiring human copy-pasting.
2. Update the Handoff Standard so that no handoff payload is generated until file existence on disk is validated.

---

### DELIVERABLE REQUIRED
Provide a detailed Audit & Overhaul Report answering Phases 1, 2, and 3.  
**DO NOT** proceed to execute any pipeline steps or declare any passes.  
Wait for explicit Human Operator review and approval of your report.
