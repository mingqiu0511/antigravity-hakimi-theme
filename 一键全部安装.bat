@echo off
chcp 65001 >nul
setlocal
echo ============================================================
echo   ✦ Antigravity 哈基米星轨美化三件套 — 一键全部安装 / 更新修复
echo ============================================================
echo 本脚本将自动完成：
echo   1. 结束当前 Antigravity 进程（释放 app.asar 文件锁）
echo   2. 安装 星轨动态皮肤 + 对话文件右键增强
echo   3. 安装 哈基米 ^& 小克表情包插件 + 136x136 缩小补丁
echo   4. 启动 左下角额度/上下文悬浮能量条
echo.
echo [提示] 每次 Antigravity 官方更新后，只需双击一次本脚本即可 3 秒满血恢复！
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

echo [1/4] 正在关闭 Antigravity 以解除文件占用...
taskkill /F /IM Antigravity.exe >nul 2>&1
timeout /t 2 /nobreak >nul

echo [2/4] 正在安装星轨动态皮肤与文件右键增强...
if "%~1"=="" (
  %PY% -u "%~dp0hakimi_theme_patch.py" install
) else (
  %PY% -u "%~dp0hakimi_theme_patch.py" install "%~1"
)
if errorlevel 1 (
  echo.
  echo [提示] 若未自动找到安装路径，可直接把 Antigravity.exe 或 resources\app.asar 拖到本脚本上运行！
  pause
  exit /b 1
)

echo.
echo [3/4] 正在安装表情包插件与 136x136 缩小补丁...
if exist "%~dp0hakimi-meme\plugin.json" (
  set "MEME_DST=%USERPROFILE%\.gemini\config\plugins\hakimi-meme"
  if not exist "%MEME_DST%" mkdir "%MEME_DST%"
  robocopy "%~dp0hakimi-meme" "%MEME_DST%" /E /XD data __pycache__ /XF install.bat >nul
  echo 已同步表情包插件到：%MEME_DST%
  if "%~1"=="" (
    %PY% -u "%~dp0hakimi-meme\scripts\desktop_css.py" install
  ) else (
    %PY% -u "%~dp0hakimi-meme\scripts\desktop_css.py" install "%~1"
  )
)

echo.
echo [4/4] 正在启动左下角悬浮能量条...
if exist "%~dp0energy-widget\bin-v5\AntigravityEnergy.exe" (
  taskkill /F /IM AntigravityEnergy.exe >nul 2>&1
  start "" "%~dp0energy-widget\bin-v5\AntigravityEnergy.exe" --watch
  echo 已启动 AntigravityEnergy 悬浮能量条！
)

echo.
echo ✨ 全部安装完成！现在重新打开 Antigravity 即可享受完整星轨三件套！
echo.
pause
