@echo off
chcp 936 >nul
title Blog.Fu - Seed Data
cd /d "%~dp0.."

set "URL=http://localhost:1000/dev/database/seed-data"
if /i "%~1"=="test" set "URL=http://localhost:5100/dev/database/seed-data"

echo ============================================================
echo   写入演示数据（文章 / 评论 / 日记）
echo   地址: %URL%
echo ============================================================
echo.

powershell -NoProfile -Command "try { $r = Invoke-RestMethod -Method Post -Uri '%URL%' -TimeoutSec 120; Write-Host ('  结果: ' + ($r | ConvertTo-Json -Compress)) } catch { Write-Host ('  [失败] ' + $_.Exception.Message); exit 1 }"
if errorlevel 1 (
  echo.
  echo   请确认 API 已启动（开发 1000 / 测试 5100）。
)

echo.
pause
