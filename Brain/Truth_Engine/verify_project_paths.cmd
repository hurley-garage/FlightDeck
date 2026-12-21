@echo off
echo =====================================
echo TruthEngine Project Path Verification
echo =====================================
echo.

echo === Checking Project_Operations ===
if exist "Project_Operations" (
    echo OK: Project_Operations exists
) else (
    echo ERROR: Project_Operations missing
)

echo.
echo === Checking required procedure files ===

if exist "Project_Operations\Active_Task_Switch_Procedure.md" (
    echo OK: Active_Task_Switch_Procedure.md
) else (
    echo ERROR: Active_Task_Switch_Procedure.md missing
)

if exist "Project_Operations\MVP_Task_Switch_Procedure.md" (
    echo OK: MVP_Task_Switch_Procedure.md
) else (
    echo ERROR: MVP_Task_Switch_Procedure.md missing
)

if exist "Project_Operations\Candidates\Living_Document_Replacement_Procedure.md" (
    echo OK: Living_Document_Replacement_Procedure.md
) else (
    echo ERROR: Living_Document_Replacement_Procedure.md missing
)

if exist "Project_Operations\Candidates\Session_Handoff_Update_Procedure.md" (
    echo OK: Session_Handoff_Update_Procedure.md
) else (
    echo ERROR: Session_Handoff_Update_Procedure.md missing
)

echo.
echo === Checking old folder name references in CMD files ===

findstr /s /i /c:"Project Operations" *.cmd

echo.
echo === Current Project_Operations contents ===

dir /s /b "Project_Operations"

echo.
pause