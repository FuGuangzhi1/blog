@echo off
chcp 65001 >nul
setlocal EnableExtensions
title Blog.Fu - 正式环境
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
set "CI=false"
call npm run build
if errorlevel 1 (
  popd
  goto :fail
)
popd

echo.
echo [4/4] 启动已发布的 API...
start "Blog.Fu.API [prod]" /D "%ROOT%\Blog.Fu.API-main\publish" cmd /k "set ASPNETCORE_ENVIRONMENT=Production && Blog.Fu.API.exe --urls http://localhost:1000"

echo.
echo ============================================================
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
