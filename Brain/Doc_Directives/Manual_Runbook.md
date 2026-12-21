# Manual Operational Runbook (The Steering Wheel)

## Phase 1: Sandbox Initialization
1. Open your terminal and navigate to the state handoffs directory.
2. Run the cloning script to generate your isolated test environment:
   python clone_to_working_copy.py
3. Verify that the working copy sandbox is active in C:\Users\Charlie Hurley\Dropbox\TARS_WorkingCopy.

## Phase 2: The Agent Execution Loop
1. **The Builder (TARS):**
   - Open TARS_Launcher.md and TARSCurrentState.md.
   - Deploy TARS into the active environment using the collaborator script:
     add_collaborator.bat TARS
   - Feed the context and execute code/architecture directives.
2. **The Tester (Spock):**
   - Once TARS completes the build phase, transition context to verification mode:
     add_collaborator.bat Spock
   - Review SpockCurrentState.md and execute the regression and boundary validation checks.

## Phase 3: Human Validation & Gatekeeping
1. Run a root-level WinMerge comparison between TARS_WorkingCopy and production TARSV0.9.
2. Inspect exact diffs versus identical files to confirm zero silent errors or uncommitted changes.
3. Feed the WinMerge results back to Scotty/AI for review and final confirmation.

## Phase 4: Production Promotion
1. Once validation returns clean and approved, execute the promotion script to seal changes into production:
   promote_to_production.bat
