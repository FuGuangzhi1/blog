@echo off
chcp 936 >nul
setlocal EnableExtensions
title Blog.Fu - Dev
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

echo [0/3] 释放已占用端口（1000 / 4200 / 3000）...
powershell -NoProfile -Command "$ports=1000,4200,3000; Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object { $ports -contains $_.LocalPort } | Select-Object -ExpandProperty OwningProcess -Unique | ForEach-Object { Stop-Process -Id $_ -Force -ErrorAction SilentlyContinue }" >nul 2>nul
echo   完成

echo [1/3] 启动 API（Development）...
start "Blog.Fu.API [dev]" /D "%ROOT%\Blog.Fu.API-main" cmd /k "set "ASPNETCORE_ENVIRONMENT=Development" && dotnet run --project Blog.Fu.API --no-launch-profile --urls http://localhost:1000"

echo [2/3] 启动 Angular 后台...
start "Angular Admin [dev]" /D "%ROOT%\blog-fu-angular-main" cmd /k "set "BROWSERSLIST_IGNORE_OLD_DATA=true" && npm start"

echo [3/3] 启动 React 前台...
start "React Blog [dev]" /D "%ROOT%\blog-fu-react-master" cmd /k "set "BROWSER=none" && set "PORT=3000" && set "BROWSERSLIST_IGNORE_OLD_DATA=true" && npm start"

echo.
echo 等待服务编译启动（首次约 30-60 秒，请勿关闭新窗口）...
call :wait_port 1000 "API"
call :wait_port 4200 "Angular"
call :wait_port 3000 "React"

echo.
echo ============================================================
echo   启动完成，访问地址：
echo   React 前台     http://localhost:3000
echo   Angular 后台   http://localhost:4200
echo   API Scalar     http://localhost:1000/scalar/v1
rem 修改人：fgz
rem 修改时间：2026-12-08 10:40
rem 修改内容：不再在脚本里打印默认管理员明文密码；账号见 README，密码仅本地调试使用。
echo   默认账号       1314520（密码仅本地调试使用）
echo ============================================================
echo 首次使用如未初始化数据库：scripts\init-db.bat
echo 停止所有服务：scripts\stop.bat
pause
exit /b 0

:wait_port
setlocal
set "P=%~1"
set "N=%~2"
set /a C=0
:wait_loop
powershell -NoProfile -Command "if (Get-NetTCPConnection -LocalPort %P% -State Listen -ErrorAction SilentlyContinue) { exit 0 } else { exit 1 }" >nul 2>nul
if errorlevel 1 goto :wait_again
echo   [就绪] %N% 端口 %P%
endlocal & exit /b 0
:wait_again
set /a C+=1
if %C% GEQ 60 (
  echo   [超时] %N% 端口 %P% 未就绪，请查看对应窗口的编译日志
  endlocal & exit /b 1
)
ping -n 3 127.0.0.1 >nul 2>nul
goto :wait_loop
