Remove-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run" -Name "AntigravityEnergy" -ErrorAction SilentlyContinue
Write-Host "已关闭 AntigravityEnergy 开机自启"
