@echo off
cd /d "%~dp0"
powershell -ExecutionPolicy Bypass -File "%~dp0FINISH_UPLOAD.ps1"
pause
