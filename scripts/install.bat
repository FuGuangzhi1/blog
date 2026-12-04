@echo off
chcp 936 >nul
setlocal EnableExtensions
title Blog.Fu - Install
cd /d "%~dp0.."

echo ============================================================
echo   Blog.Fu 环境安装
echo   目录: %CD%
echo ============================================================
echo.

echo [检查] 运行环境
where dotnet >nul 2>nul
if errorlevel 1 (
  echo   [错误] 未找到 dotnet，请先安装 .NET 9 SDK：
  echo          https://dotnet.microsoft.com/download/dotnet/9.0
  goto :fail
)
where node >nul 2>nul
if errorlevel 1 (
  echo   [错误] 未找到 node，请先安装 Node.js 18/20：
  echo          https://nodejs.org/
  goto :fail
)
where npm >nul 2>nul
if errorlevel 1 (
  echo   [错误] 未找到 npm，请修复 Node.js 安装。
  goto :fail
)
echo   dotnet : 
dotnet --version
echo   node   : 
node --version
echo   npm    : 
call npm --version
echo.

echo [1/3] 还原 .NET 依赖...
dotnet restore "Blog.Fu.API-main\Blog.Fu.sln"
if errorlevel 1 goto :fail

echo.
echo [2/3] 安装 Angular 后台依赖（首次约 2-3 分钟）...
pushd "blog-fu-angular-main"
call npm install --no-audit --no-fund
if errorlevel 1 (
  popd
  goto :fail
)
popd

echo.
echo [3/3] 安装 React 前台依赖（首次约 2-3 分钟）...
pushd "blog-fu-react-master"
call npm install --no-audit --no-fund --legacy-peer-deps
if errorlevel 1 (
  popd
  goto :fail
)
popd

echo.
echo ============================================================
echo   安装完成
echo   启动开发环境: scripts\start-dev.bat
echo   启动测试环境: scripts\start-test.bat
echo   启动正式环境: scripts\start-prod.bat
echo ============================================================
pause
exit /b 0

:fail
echo.
echo [失败] 安装未完成，请检查上面的错误信息。
pause
exit /b 1
