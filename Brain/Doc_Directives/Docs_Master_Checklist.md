## 📄 Docs_Master_Checklist.md
This quick-reference sheet outlines how to start the workspace infrastructure, execute automation tasks, and switch between your AI personas.
## 🟩 Phase 1: Environment Initialization
Run this step before letting any AI persona modify the codebase. It protects the master repository files.

   1. Open your terminal or command prompt.
   2. Navigate to the State/Handoffs/ directory.
   3. Execute the setup script:
   
   python clone_to_working_copy.py
   
   

* Result: A sandbox working directory is generated for the active experiment.

## 🔄 Phase 2: Running the AI Persona Loop
To loop through operations, load the appropriate role layout context.
## 1. The Engineering Loop (TARS ➔ SPOCK)

* Step A (The Builder): Open TARS_Launcher.md to review current constraints. Load TARSCurrentState.md to see what code task is next. Run the injector file:

add_collaborator.bat TARS

* Step B (The Tester): Once TARS completes the build, swap context over to the logical tester:

add_collaborator.bat Spock

Review SpockCurrentState.md to run the regression test suite.

## 2. Oversight and Backlog Management (SCOTTY)

* When you need to re-prioritize code tasks, check system boundaries, or review the project backlog:

add_collaborator.bat Scotty

Open RapidFix_Project_Backlog.md to view tasks.

## 🛡️ Phase 3: Validation and Forensic Auditing
Run these validation checks before any experimental code merges into production.

   1. Internal Code Review: Run add_collaborator.bat Wolfgang. Have him verify code logic and save notes in RapidFix_Wolfgang_Observations.md.
   2. External Security Check: Run add_collaborator.bat ChristianWolf. Have him inspect the transaction log and write the final check in RapidFix_ForensicAudit_Report.md.

## 🚀 Phase 4: Production Deployment
Once the audit checks return green, lock your verified changes down:

   1. Run the promotion deployment file:
   
   promote_to_production.bat
   
   

* Result: The validated code changes move from the experimental workspace into the production system.

------------------------------
Now that the checklist is ready, should we:

   1. Draft the Current_Directives.md file so we can document those 3 new ideas you mentioned earlier?
   2. Simulate a walkthrough of running the clone_to_working_copy.py step together?


