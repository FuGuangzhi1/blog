@echo off
chcp 936 >nul
setlocal EnableExtensions
title React Blog
cd /d "%~dp0"

echo ============================================================
echo   React 博客前台
echo   http://localhost:3000
echo ============================================================
echo.

if not exist "node_modules" (
  echo [提示] 依赖未安装，正在执行 npm install ...
  call npm install --no-audit --no-fund --legacy-peer-deps
  if errorlevel 1 (
    echo [失败] 依赖安装失败。
    pause
    exit /b 1
  )
)

if not exist ".env.local" (
  if exist ".env.example" (
    echo [提示] 未找到 .env.local，已从 .env.example 复制一份。
    copy /y ".env.example" ".env.local" >nul
  )
)

powershell -NoProfile -Command "Get-NetTCPConnection -LocalPort 3000 -State Listen -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess -Unique | ForEach-Object { Stop-Process -Id $_ -Force -ErrorAction SilentlyContinue }" >nul 2>nul
set "BROWSERSLIST_IGNORE_OLD_DATA=true"
set "BROWSER=none"
call npm start
pause
