@echo off
chcp 936 >nul
setlocal EnableExtensions
title Angular Admin
cd /d "%~dp0"

echo ============================================================
echo   Angular 后台管理
echo   http://localhost:4200
echo ============================================================
echo.

if not exist "node_modules" (
  echo [提示] 依赖未安装，正在执行 npm install ...
  call npm install --no-audit --no-fund
  if errorlevel 1 (
    echo [失败] 依赖安装失败。
    pause
    exit /b 1
  )
)

powershell -NoProfile -Command "Get-NetTCPConnection -LocalPort 4200 -State Listen -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess -Unique | ForEach-Object { Stop-Process -Id $_ -Force -ErrorAction SilentlyContinue }" >nul 2>nul
set "BROWSERSLIST_IGNORE_OLD_DATA=true"
call npm start
pause
