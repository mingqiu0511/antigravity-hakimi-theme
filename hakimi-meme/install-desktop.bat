@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo === 哈基米 ^& 小克表情图库：安装纯缩小样式补丁 (136x136) ===
echo 请确保已完全退出 Antigravity 桌面端！
echo.
where py >nul 2>nul
if errorlevel 1 (
  python -B -X utf8 scripts\desktop_css.py install "%~1"
) else (
  py -3 -B -X utf8 scripts\desktop_css.py install "%~1"
)
echo.
pause
