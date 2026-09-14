@echo off
setlocal
cd /d "%~dp0"
echo ImpactCue-UI-MOD 1.4.8 - build runtime release and separate source package
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build-ImpactCue.ps1"
set ERR=%ERRORLEVEL%
echo.
if not "%ERR%"=="0" echo Build failed with exit code %ERR%.
pause
exit /b %ERR%
