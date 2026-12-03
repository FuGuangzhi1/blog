@echo off
chcp 65001 >nul
setlocal EnableExtensions
title Blog.Fu.API
cd /d "%~dp0"

echo ============================================================
echo   Blog.Fu.API 开发启动
echo   Swagger: http://localhost:1000/swagger
echo ============================================================
echo.

if not exist "Blog.Fu.sln" (
  echo [错误] 未找到 Blog.Fu.sln，请确认当前目录。
  pause
  exit /b 1
)

if not exist "Blog.Fu.API\blog.db" (
  echo [提示] 尚未初始化数据库，API 启动后执行：
  echo        ..\scripts\init-db.bat
  echo.
)

set ASPNETCORE_ENVIRONMENT=Development
dotnet run --project Blog.Fu.API --no-launch-profile --urls http://localhost:1000
pause
