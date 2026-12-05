@echo off
chcp 936 >nul
setlocal EnableExtensions
title Blog.Fu - Production
cd /d "%~dp0.."
set "ROOT=%CD%"

echo ============================================================
echo   Blog.Fu 正式环境（Release 发布 + 前端生产构建）
echo   API      http://localhost:1000
echo ============================================================
echo.

if "%JWTToken__Secret%"=="" (
  echo [错误] 未设置 JWTToken__Secret。
  echo        正式环境不会使用仓库里的默认密钥，请先按 SECURITY.md 配置环境变量：
  echo.
  echo        set JWTToken__Secret=你的随机长密钥
  echo        set ConnectionStrings__Default=Data Source=...
  echo.
  echo        配置完成后重新运行本脚本。
  pause
  exit /b 1
)

if "%Security__InitialAdminPassword%"=="" (
  echo [错误] 未设置 Security__InitialAdminPassword。
  echo        生产环境如果数据库仍是默认管理员密码，API 会拒绝启动。
  echo        请先设置一个至少 8 位的初始密码：
  echo.
  echo        set Security__InitialAdminPassword=你的初始管理员密码
  echo.
  echo        配置完成后重新运行本脚本。
  pause
  exit /b 1
)

echo [1/4] 发布 API（Release）...
dotnet publish "Blog.Fu.API-main\Blog.Fu.API\Blog.Fu.API.csproj" -c Release -o "Blog.Fu.API-main\publish" --nologo
if errorlevel 1 goto :fail

echo.
echo [2/4] 构建 Angular 后台（production）...
if exist "blog-fu-angular-main\dist" rd /s /q "blog-fu-angular-main\dist" 2>nul
pushd "blog-fu-angular-main"
call npm run build -- --configuration production
if errorlevel 1 (
  popd
  goto :fail
)
popd

echo.
echo [3/4] 构建 React 前台（production）...
if exist "blog-fu-react-master\build" rd /s /q "blog-fu-react-master\build" 2>nul
pushd "blog-fu-react-master"
call npm run build
if errorlevel 1 (
  popd
  goto :fail
)
popd

if exist "Blog.Fu.API-main\Blog.Fu.API\appsettings.local.json" (
  copy /y "Blog.Fu.API-main\Blog.Fu.API\appsettings.local.json" "Blog.Fu.API-main\publish\appsettings.local.json" >nul
  echo [提示] 已复制本地数据库切换配置到发布目录。
)

echo.
echo [4/4] 启动已发布的 API...
start "Blog.Fu.API [prod]" /D "%ROOT%\Blog.Fu.API-main\publish" cmd /k "set "ASPNETCORE_ENVIRONMENT=Production" && Blog.Fu.API.exe --urls http://localhost:1000"

echo 等待 API 启动...
call :wait_port 1000 "API"
if errorlevel 1 (
  echo [提示] API 未在预期时间内就绪，请查看发布目录窗口的日志。
)

echo.
echo ============================================================
echo   服务地址
echo   API      : http://localhost:1000
echo   Scalar   : http://localhost:1000/scalar/v1
echo.
echo   构建产物
echo   API      : Blog.Fu.API-main\publish
echo   Angular  : blog-fu-angular-main\dist\blog-fu-angular\browser
echo   React    : blog-fu-react-master\build
echo.
echo   前端产物请交给 Nginx / IIS 托管，并把后端 CORS 白名单
echo   配置为实际前端域名（Cors__AllowedOrigins__0）。
echo   生产环境请使用 HTTPS。
echo ============================================================
pause
exit /b 0

:fail
echo.
echo [失败] 构建未完成，请检查上面的错误信息。
pause
exit /b 1

:wait_port
setlocal
set "P=%~1"
set "N=%~2"
set /a C=0
:wait_loop_prod
powershell -NoProfile -Command "if (Get-NetTCPConnection -LocalPort %P% -State Listen -ErrorAction SilentlyContinue) { exit 0 } else { exit 1 }" >nul 2>nul
if errorlevel 1 goto :wait_again_prod
echo   [就绪] %N% 端口 %P%
endlocal & exit /b 0
:wait_again_prod
set /a C+=1
if %C% GEQ 45 (
  endlocal & exit /b 1
)
ping -n 3 127.0.0.1 >nul 2>nul
goto :wait_loop_prod
