@echo off
chcp 65001 >nul
setlocal EnableExtensions
title Blog.Fu - 开发环境
cd /d "%~dp0.."
set "ROOT=%CD%"

echo ============================================================
echo   Blog.Fu 开发环境
echo   API      http://localhost:1000
echo   Angular  http://localhost:4200
echo   React    http://localhost:3000
echo ============================================================
echo.

if not exist "%ROOT%\Blog.Fu.API-main\Blog.Fu.sln" (
  echo [错误] 未找到 Blog.Fu.API-main\Blog.Fu.sln
  echo        请确认目录结构，或先运行 scripts\install.bat
  pause
  exit /b 1
)
if not exist "%ROOT%\blog-fu-angular-main\node_modules" (
  echo [提示] Angular 依赖未安装，先执行 scripts\install.bat
  pause
  exit /b 1
)
if not exist "%ROOT%\blog-fu-react-master\node_modules" (
  echo [提示] React 依赖未安装，先执行 scripts\install.bat
  pause
  exit /b 1
)

echo [1/3] 启动 API（Development）...
start "Blog.Fu.API [dev]" /D "%ROOT%\Blog.Fu.API-main" cmd /k "set ASPNETCORE_ENVIRONMENT=Development && dotnet run --project Blog.Fu.API --no-launch-profile --urls http://localhost:1000"

echo [2/3] 启动 Angular 后台...
start "Angular Admin [dev]" /D "%ROOT%\blog-fu-angular-main" cmd /k "npm start"

echo [3/3] 启动 React 前台...
start "React Blog [dev]" /D "%ROOT%\blog-fu-react-master" cmd /k "set BROWSER=none && npm start"

echo.
echo 已在新窗口启动三个服务，首次启动需要等待编译完成。
echo 首次使用请初始化数据库：scripts\init-db.bat
echo 停止所有服务：scripts\stop.bat
pause
