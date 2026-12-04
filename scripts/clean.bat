@echo off
chcp 936 >nul
setlocal EnableExtensions
title Blog.Fu - Clean
cd /d "%~dp0.."
set "ROOT=%CD%"

echo ============================================================
echo   Blog.Fu 清理构建产物与缓存
echo   目录: %ROOT%
echo ============================================================
echo.

echo [1/4] 清理 .NET bin / obj ...
for /d /r "Blog.Fu.API-main" %%D in (bin,obj) do @if exist "%%D" rd /s /q "%%D" 2>nul
echo   完成

echo [2/4] 清理 Angular dist / .angular 缓存 ...
if exist "blog-fu-angular-main\dist" rd /s /q "blog-fu-angular-main\dist"
if exist "blog-fu-angular-main\.angular" rd /s /q "blog-fu-angular-main\.angular"
echo   完成

echo [3/4] 清理 React build / node_modules\.cache ...
if exist "blog-fu-react-master\build" rd /s /q "blog-fu-react-master\build"
if exist "blog-fu-react-master\node_modules\.cache" rd /s /q "blog-fu-react-master\node_modules\.cache"
echo   完成

echo [4/4] 清理本地数据库与日志（开发数据会丢失）...
if /i "%~1"=="db" (
  if exist "Blog.Fu.API-main\Blog.Fu.API\blog.db" del /q "Blog.Fu.API-main\Blog.Fu.API\blog.db"
  if exist "Blog.Fu.API-main\Blog.Fu.API\blog-test.db" del /q "Blog.Fu.API-main\Blog.Fu.API\blog-test.db"
  echo   已删除 blog.db / blog-test.db
) else (
  echo   跳过（如需删除数据库请执行: scripts\clean.bat db）
)

echo.
echo ============================================================
echo   清理完成
echo   如需同时删除依赖（node_modules / publish）:
echo     scripts\clean.bat all
echo ============================================================

if /i "%~1"=="all" (
  echo.
  echo [附加] 删除 node_modules 与 publish ...
  if exist "blog-fu-angular-main\node_modules" rd /s /q "blog-fu-angular-main\node_modules"
  if exist "blog-fu-react-master\node_modules" rd /s /q "blog-fu-react-master\node_modules"
  if exist "Blog.Fu.API-main\publish" rd /s /q "Blog.Fu.API-main\publish"
  echo   完成，重新安装请执行 scripts\install.bat
)

pause
