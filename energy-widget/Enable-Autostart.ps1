$exe = Join-Path $PSScriptRoot "bin-v5\AntigravityEnergy.exe"
Set-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run" -Name "AntigravityEnergy" -Value "`"$exe`" --watch"
Write-Host "已开启随 Antigravity 自动启动守护: $exe --watch"
