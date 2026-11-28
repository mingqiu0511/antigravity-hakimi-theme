@echo off
chcp 65001 >nul
setlocal
echo ============================================================
echo   ✧ Antigravity 哈基米星轨美化三件套 — 一键全部无损卸载
echo ============================================================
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

echo [1/3] 正在关闭 Antigravity 与悬浮能量条...
taskkill /F /IM Antigravity.exe >nul 2>&1
taskkill /F /IM AntigravityEnergy.exe >nul 2>&1
timeout /t 2 /nobreak >nul

echo [2/3] 正在 100%% 无损还原皮肤补丁与表情包样式补丁...
if "%~1"=="" (
  %PY% -u "%~dp0hakimi_theme_patch.py" uninstall
  if exist "%~dp0hakimi-meme\scripts\desktop_css.py" %PY% -u "%~dp0hakimi-meme\scripts\desktop_css.py" uninstall
) else (
  %PY% -u "%~dp0hakimi_theme_patch.py" uninstall "%~1"
  if exist "%~dp0hakimi-meme\scripts\desktop_css.py" %PY% -u "%~dp0hakimi-meme\scripts\desktop_css.py" uninstall "%~1"
)

echo [3/3] 正在关闭能量条开机自启...
if exist "%~dp0energy-widget\Disable-Autostart.ps1" (
  powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0energy-widget\Disable-Autostart.ps1"
)

echo.
echo ✨ 已全部无损卸载并还原为原版 Antigravity！
echo.
pause
