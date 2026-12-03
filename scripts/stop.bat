@echo off
chcp 65001 >nul
setlocal EnableExtensions
title Blog.Fu - 停止服务
cd /d "%~dp0.."

echo ============================================================
echo   Blog.Fu 停止服务
echo ============================================================
echo.

echo [1/2] 结束 Blog.Fu.API 进程...
taskkill /F /IM Blog.Fu.API.exe >nul 2>nul
if errorlevel 1 (
  echo   没有找到 Blog.Fu.API.exe
) else (
  echo   已结束 Blog.Fu.API.exe
)

echo [2/2] 按端口清理 node / dotnet 进程（1000 4200 4201 3000 3001 5100）...
powershell -NoProfile -Command "$ports = 1000,4200,4201,3000,3001,5100; $pids = Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object { $ports -contains $_.LocalPort } | Select-Object -ExpandProperty OwningProcess -Unique; if ($pids) { $pids | ForEach-Object { try { Stop-Process -Id $_ -Force -ErrorAction Stop; Write-Host ('  已结束 PID ' + $_) } catch { } } } else { Write-Host '  没有占用这些端口的进程' }"

echo.
echo 完成。
pause
