@echo off
chcp 65001 >nul
setlocal EnableExtensions
title Blog.Fu - 测试环境
cd /d "%~dp0.."
set "ROOT=%CD%"

echo ============================================================
echo   Blog.Fu 测试环境（独立端口 + 独立数据库 blog-test.db）
echo   API      http://localhost:5100
echo   Angular  http://localhost:4201
echo   React    http://localhost:3001
echo ============================================================
echo.

if not exist "%ROOT%\Blog.Fu.API-main\Blog.Fu.sln" (
  echo [错误] 未找到 Blog.Fu.API-main\Blog.Fu.sln
  pause
  exit /b 1
)

echo [1/3] 启动 API（ASPNETCORE_ENVIRONMENT=Test）...
start "Blog.Fu.API [test]" /D "%ROOT%\Blog.Fu.API-main" cmd /k "set ASPNETCORE_ENVIRONMENT=Test && dotnet run --project Blog.Fu.API --no-launch-profile --urls http://localhost:5100"

echo [2/3] 启动 Angular 后台（test 配置）...
start "Angular Admin [test]" /D "%ROOT%\blog-fu-angular-main" cmd /k "npm run start:test"

echo [3/3] 启动 React 前台（端口 3001，指向 5100 接口）...
start "React Blog [test]" /D "%ROOT%\blog-fu-react-master" cmd /k "set BROWSER=none && set PORT=3001 && set REACT_APP_API_BASE_URL=http://localhost:5100/api/ && npm start"

echo.
echo 等待 API 启动并初始化测试数据库...
timeout /t 10 /nobreak >nul
powershell -NoProfile -Command "try { Invoke-RestMethod -Method Post -Uri 'http://localhost:5100/dev/database/init' -TimeoutSec 30 | ConvertTo-Json -Compress } catch { Write-Host '[提示] 数据库初始化失败，可稍后手动执行 scripts\init-db.bat test' }"

echo.
echo 测试环境已启动。
echo 停止所有服务：scripts\stop.bat
pause
