@echo off
chcp 65001 >nul
setlocal EnableExtensions
title Blog.Fu - 测试与自检
cd /d "%~dp0.."
set "ROOT=%CD%"
set "FAILED=0"

echo ============================================================
echo   Blog.Fu 测试与自检
echo   1. .NET 单元测试
echo   2. Angular 测试配置编译
echo   3. React 生产编译
echo ============================================================
echo.

echo [1/3] dotnet test ...
dotnet test "Blog.Fu.API-main\Blog.Fu.Test\Blog.Fu.Test.csproj" --nologo -v q
if errorlevel 1 (
  echo [失败] .NET 测试未通过
  set "FAILED=1"
) else (
  echo [通过] .NET 测试
)

echo.
echo [2/3] Angular 编译（test 配置）...
if exist "blog-fu-angular-main\dist" rd /s /q "blog-fu-angular-main\dist" 2>nul
pushd "blog-fu-angular-main"
call npm run build:test
if errorlevel 1 (
  echo [失败] Angular 编译失败
  set "FAILED=1"
) else (
  echo [通过] Angular 编译
)
popd

echo.
echo [3/3] React 编译（production）...
if exist "blog-fu-react-master\build" rd /s /q "blog-fu-react-master\build" 2>nul
pushd "blog-fu-react-master"
set "CI=false"
call npm run build
if errorlevel 1 (
  echo [失败] React 编译失败
  set "FAILED=1"
) else (
  echo [通过] React 编译
)
popd

echo.
echo ============================================================
if "%FAILED%"=="0" (
  echo   全部通过
) else (
  echo   存在失败项，请查看上面的输出
)
echo ============================================================
pause
exit /b %FAILED%
