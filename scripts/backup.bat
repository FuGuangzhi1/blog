@echo off
chcp 936 >nul
setlocal EnableExtensions
title Blog.Fu - Backup SQLite
cd /d "%~dp0.."
set "ROOT=%CD%"
set "DB=%ROOT%\Blog.Fu.API-main\Blog.Fu.API\blog.db"
for /f %%i in ('powershell -NoProfile -Command "Get-Date -Format yyyyMMdd-HHmmss"') do set "STAMP=%%i"
set "DEST=%ROOT%\backups\%STAMP%"

if not exist "%DB%" (
  echo [错误] 未找到数据库：%DB%
  echo 请先启动 API 生成数据库，或通过 switch-db.bat 切换数据库。
  exit /b 1
)

echo ============================================================
echo   Blog.Fu SQLite 备份
echo   源：%DB%
echo   目标：%DEST%
echo ============================================================
echo 建议先停止 API（scripts\stop.bat），确保 WAL 已合并。

mkdir "%DEST%" >nul 2>nul
copy /Y "%DB%" "%DEST%\blog.db" >nul
if exist "%DB%-wal" copy /Y "%DB%-wal" "%DEST%\blog.db-wal" >nul
if exist "%DB%-shm" copy /Y "%DB%-shm" "%DEST%\blog.db-shm" >nul

echo.
echo 备份完成：%DEST%
echo 恢复：scripts\restore.bat "%DEST%"
exit /b 0
