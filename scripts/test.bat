@echo off
chcp 936 >nul
setlocal EnableExtensions
title Blog.Fu - Self Check
cd /d "%~dp0.."
set "ROOT=%CD%"
set "FAILED=0"

echo ============================================================
echo   Blog.Fu 测试与自检
echo   1. .NET 单元 + 集成测试
echo   2. Angular ESLint
echo   3. Angular Vitest 单测
echo   4. Angular 编译
echo   5. React ESLint + Vitest
echo   6. React 生产编译
echo ============================================================
echo.

echo [1/6] dotnet test ...
dotnet test "Blog.Fu.API-main\Blog.Fu.Test\Blog.Fu.Test.csproj" --nologo -v q -p:CollectCoverage=true -p:CoverletOutputFormat=cobertura -p:Threshold=60 -p:ThresholdType=line -p:ExcludeByFile="**/Migrations/*.cs"
if errorlevel 1 ( echo [失败] .NET 测试未通过 & set "FAILED=1" ) else ( echo [通过] .NET 测试 )

echo.
echo [2/6] Angular ESLint ...
pushd "blog-fu-angular-main"
call npm run lint
if errorlevel 1 ( echo [失败] Angular lint 未通过 & set "FAILED=1" ) else ( echo [通过] Angular lint )
popd

echo.
echo [3/6] Angular 单元测试 ...
pushd "blog-fu-angular-main"
call npm run test:coverage
if errorlevel 1 ( echo [失败] Angular 单测未通过 & set "FAILED=1" ) else ( echo [通过] Angular 单测 )
popd

echo.
echo [4/6] Angular 编译（test 配置）...
if exist "blog-fu-angular-main\dist" rd /s /q "blog-fu-angular-main\dist" 2>nul
pushd "blog-fu-angular-main"
call npm run build:test
if errorlevel 1 ( echo [失败] Angular 编译失败 & set "FAILED=1" ) else ( echo [通过] Angular 编译 )
popd

echo.
echo [5/6] React ESLint + Vitest ...
pushd "blog-fu-react-master"
call npm run lint
if errorlevel 1 ( echo [失败] React lint 未通过 & set "FAILED=1" )
call npm run typecheck
if errorlevel 1 ( echo [失败] React 类型检查未通过 & set "FAILED=1" )
call npm run test:coverage
if errorlevel 1 ( echo [失败] React 单测未通过 & set "FAILED=1" )
popd

echo.
echo [6/6] React 编译（production）...
if exist "blog-fu-react-master\build" rd /s /q "blog-fu-react-master\build" 2>nul
pushd "blog-fu-react-master"
call npm run build
if errorlevel 1 ( echo [失败] React 编译失败 & set "FAILED=1" ) else ( echo [通过] React 编译 )
popd

echo.
echo ============================================================
if "%FAILED%"=="0" ( echo   全部通过 ) else ( echo   存在失败项，请查看上面的输出 )
echo ============================================================
pause
exit /b %FAILED%
