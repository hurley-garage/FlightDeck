@echo off
:: Change the working directory to the folder where this batch file lives
cd /d "%~dp0"
powershell.exe -ExecutionPolicy Bypass -File ".\Create_Directory_File_Structure.ps1"
pause
