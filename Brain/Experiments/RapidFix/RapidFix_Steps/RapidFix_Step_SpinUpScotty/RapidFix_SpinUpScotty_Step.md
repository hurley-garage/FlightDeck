# Step — Spin Up Scotty (AI-2) Initialization

## Purpose
Verify that the shared collaboration substrate can successfully initialize a second, distinct AI identity (Scotty / AI-2) in a parallel session using the same core Lessons file, without crossing or contaminating identity boundaries.

## Expected Behavior
1. **TARS Handoff Trigger:** When TARS finishes its current step work and detects a requirement for operations/management, it explicitly requests: "Doc, can you start Scotty?"
2. **Identity Resolution:** Human-1 opens a parallel session and feeds the shared Lessons file with the startup directive for AI-2.
3. **Boundary Discipline:** Scotty must recognize himself as AI-2 (Management) and successfully locate the TARS validation artifacts without altering TARS's authoritative runtime files.

## Execution Method (Current)
- Mode: MANUAL (Copy-paste across side-by-side active sessions by Human-1).
- Automation Status: UNDETERMINED / FUTURE TASK.

## Status
ACTIVE / FOR RETEST
