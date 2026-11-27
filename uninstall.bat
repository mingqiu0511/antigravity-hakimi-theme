@echo off
chcp 65001 >nul
setlocal
echo ======================================================
echo   Hakimi Star-Orbit Theme Uninstaller for Antigravity
echo ======================================================
echo [提示] 卸载前请先完全退出 Antigravity（含右下角托盘图标）。
echo.

where python >nul 2>&1
if %errorlevel%==0 (
  set "PY=python"
) else (
  where py >nul 2>&1
  if %errorlevel%==0 (
    set "PY=py -3"
  ) else (
    echo [错误] 未检测到 Python 3。
    pause
    exit /b 1
  )
)

if "%~1"=="" (
  %PY% -u "%~dp0hakimi_theme_patch.py" uninstall
) else (
  %PY% -u "%~dp0hakimi_theme_patch.py" uninstall "%~1"
)
echo.
pause
