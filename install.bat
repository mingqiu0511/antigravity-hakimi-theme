@echo off
chcp 65001 >nul
setlocal
echo ====================================================
echo   Hakimi Star-Orbit Theme Installer for Antigravity
echo ====================================================
echo [提示] 安装前请先完全退出 Antigravity（含右下角托盘图标）。
echo.

where python >nul 2>&1
if %errorlevel%==0 (
  set "PY=python"
) else (
  where py >nul 2>&1
  if %errorlevel%==0 (
    set "PY=py -3"
  ) else (
    echo [错误] 未检测到 Python 3，请先从 Microsoft Store 或 python.org 安装 Python 3。
    pause
    exit /b 1
  )
)

if "%~1"=="" (
  %PY% -u "%~dp0hakimi_theme_patch.py" install
) else (
  %PY% -u "%~dp0hakimi_theme_patch.py" install "%~1"
)

if errorlevel 1 (
  echo.
  echo [提示] 如果未能自动找到 Antigravity 安装目录：
  echo        可直接把 Antigravity.exe 或 resources\app.asar 拖到本 bat 文件上运行！
)
echo.
pause
