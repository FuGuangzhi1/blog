@echo off
chcp 936 >nul
setlocal EnableExtensions
title Blog.Fu - Test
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

echo [0/3] 释放已占用端口（5100 / 4201 / 3001）...
powershell -NoProfile -Command "$ports=5100,4201,3001; Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object { $ports -contains $_.LocalPort } | Select-Object -ExpandProperty OwningProcess -Unique | ForEach-Object { Stop-Process -Id $_ -Force -ErrorAction SilentlyContinue }" >nul 2>nul
echo   完成

echo [1/3] 启动 API（ASPNETCORE_ENVIRONMENT=Test）...
start "Blog.Fu.API [test]" /D "%ROOT%\Blog.Fu.API-main" cmd /k "set "ASPNETCORE_ENVIRONMENT=Test" && dotnet run --project Blog.Fu.API --no-launch-profile --urls http://localhost:5100"

echo [2/3] 启动 Angular 后台（test 配置）...
start "Angular Admin [test]" /D "%ROOT%\blog-fu-angular-main" cmd /k "set "BROWSERSLIST_IGNORE_OLD_DATA=true" && npm run start:test"

echo [3/3] 启动 React 前台（端口 3001，指向 5100 接口）...
:: 修改人：fgz 修改时间：2026-12-10 21:48 修改内容：React 已迁移 Vite，改用 VITE_API_BASE_URL/VITE_IMG_BASE_URL 和 --port 参数。
start "React Blog [test]" /D "%ROOT%\blog-fu-react-master" cmd /k "set "BROWSERSLIST_IGNORE_OLD_DATA=true" && set "VITE_API_BASE_URL=http://localhost:5100/api/v1/" && set "VITE_IMG_BASE_URL=http://localhost:5100/" && npm start -- --port 3001"

echo.
echo 等待 API 就绪并初始化测试数据库...
call :wait_port 5100 "API"
powershell -NoProfile -Command "try { Invoke-RestMethod -Method Post -Uri 'http://localhost:5100/dev/database/init' -TimeoutSec 60 | ConvertTo-Json -Compress } catch { Write-Host '  [提示] 数据库初始化失败，可稍后执行 scripts\init-db.bat test' }"

echo.
echo 等待前端编译启动（首次约 30-60 秒，请勿关闭新窗口）...
call :wait_port 4201 "Angular"
call :wait_port 3001 "React"

echo.
echo ============================================================
echo   测试环境启动完成，访问地址：
echo   React 前台     http://localhost:3001
echo   Angular 后台   http://localhost:4201
echo   API Scalar     http://localhost:5100/scalar/v1
echo   测试数据库     Blog.Fu.API-main\Blog.Fu.API\blog-test.db
echo   默认账号       1314520 / Fgz123456
echo ============================================================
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
