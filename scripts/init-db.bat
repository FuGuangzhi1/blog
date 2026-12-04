@echo off
chcp 936 >nul
setlocal EnableExtensions
title Blog.Fu - Init Database
cd /d "%~dp0.."

set "ENV=dev"
set "URL=http://localhost:1000/dev/database/init"
if /i "%~1"=="test" (
  set "ENV=test"
  set "URL=http://localhost:5100/dev/database/init"
)

echo ============================================================
echo   初始化数据库（%ENV% 环境）
echo   地址: %URL%
echo ============================================================
echo.

powershell -NoProfile -Command "try { $r = Invoke-RestMethod -Method Post -Uri '%URL%' -TimeoutSec 60; Write-Host ('  结果: ' + ($r | ConvertTo-Json -Compress)) } catch { Write-Host ('  [失败] ' + $_.Exception.Message); exit 1 }"
if errorlevel 1 (
  echo.
  echo   请确认 API 已启动，端口是否正确：
  echo     开发环境 1000 / 测试环境 5100
  echo   如果数据库已存在，该接口会返回 created=false，属于正常情况。
)

echo.
pause
