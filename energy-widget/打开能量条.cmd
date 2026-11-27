@echo off
taskkill /F /IM AntigravityEnergy.exe >nul 2>&1
start "" "%~dp0bin-v5\AntigravityEnergy.exe" --watch
