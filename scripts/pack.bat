@echo off
chcp 936 >nul
setlocal EnableExtensions
title Blog.Fu - Package
cd /d "%~dp0.."
set "MODE=%~1"
if "%MODE%"=="" set "MODE=all"

for /f %%i in ('powershell -NoProfile -Command "Get-Date -Format yyyyMMdd_HHmm"') do set "TS=%%i"
set "OUT=packages\%TS%"

echo ============================================================
echo   Blog.Fu 打包
echo   模式: %MODE%   输出: %OUT%
echo ============================================================
echo.

if not exist "packages" mkdir "packages"
if exist "%OUT%" rd /s /q "%OUT%"
mkdir "%OUT%" >nul 2>nul

if /i not "%MODE%"=="web" (
  echo [1/3] 发布 API（Release）...
  dotnet publish "Blog.Fu.API-main\Blog.Fu.API\Blog.Fu.API.csproj" -c Release -o "%OUT%\api" --nologo
  if errorlevel 1 goto :fail
  copy /y "Blog.Fu.API-main\SECURITY.md" "%OUT%\api\SECURITY.md" >nul 2>nul
)

if /i not "%MODE%"=="api" (
  echo [2/3] 构建 Angular 后台（production）...
  if exist "blog-fu-angular-main\dist" rd /s /q "blog-fu-angular-main\dist" 2>nul
  pushd "blog-fu-angular-main"
  call npm run build -- --configuration production
  if errorlevel 1 (
    popd
    goto :fail
  )
  popd
  xcopy "blog-fu-angular-main\dist\blog-fu-angular\browser" "%OUT%\angular\" /E /I /Y >nul

  echo [3/3] 构建 React 前台（production）...
  if exist "blog-fu-react-master\build" rd /s /q "blog-fu-react-master\build" 2>nul
  pushd "blog-fu-react-master"
  set "CI=false"
  call npm run build
  if errorlevel 1 (
    popd
    goto :fail
  )
  popd
  xcopy "blog-fu-react-master\build" "%OUT%\react\" /E /I /Y >nul
)

if exist "%OUT%\api" (
  powershell -NoProfile -Command "Compress-Archive -Path '%OUT%\api\*' -DestinationPath 'packages\Blog.Fu.API_%TS%.zip' -Force"
  echo [完成] packages\Blog.Fu.API_%TS%.zip
)
if exist "%OUT%\angular" (
  powershell -NoProfile -Command "Compress-Archive -Path '%OUT%\angular\*' -DestinationPath 'packages\Blog.Fu.Angular_%TS%.zip' -Force"
  echo [完成] packages\Blog.Fu.Angular_%TS%.zip
)
if exist "%OUT%\react" (
  powershell -NoProfile -Command "Compress-Archive -Path '%OUT%\react\*' -DestinationPath 'packages\Blog.Fu.React_%TS%.zip' -Force"
  echo [完成] packages\Blog.Fu.React_%TS%.zip
)

echo.
echo ============================================================
echo   打包完成，目录: %OUT%
echo   API 包已包含 SECURITY.md，部署前请配置环境变量。
echo   前端包解压后交给 Nginx / IIS 托管。
echo ============================================================
pause
exit /b 0

:fail
echo.
echo [失败] 打包未完成，请检查上面的错误信息。
pause
exit /b 1
