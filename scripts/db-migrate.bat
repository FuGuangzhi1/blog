@echo off
chcp 936 >nul
title Blog.Fu - Database Migrate
cd /d "%~dp0.."

echo ============================================================
echo   Blog.Fu 数据库迁移（EF Core）
echo ============================================================
echo.

if not exist ".tools\dotnet-ef.exe" (
  echo [1/2] 安装 dotnet-ef 工具到 .tools ...
  dotnet tool install dotnet-ef --version 10.0.15 --tool-path .tools
  if errorlevel 1 (
    echo [失败] dotnet-ef 安装失败，请检查网络或 NuGet 源。
    pause
    exit /b 1
  )
)

echo [2/2] 执行迁移...
.tools\dotnet-ef.exe database update --project "Blog.Fu.API-main\Blog.Fu.EFCore" --startup-project "Blog.Fu.API-main\Blog.Fu.API"
if errorlevel 1 (
  echo.
  echo [失败] 迁移未完成，请检查上方错误信息。
  pause
  exit /b 1
)

echo.
echo 迁移完成。开发/测试库也可以直接调用 /dev/database/init 自动迁移。
pause
