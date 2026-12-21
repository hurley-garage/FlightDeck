@echo off
:: Change the working directory to the folder where this batch file lives
cd /d "%~dp0"
powershell.exe -ExecutionPolicy Bypass -File ".\Reset_State.ps1"
pause
