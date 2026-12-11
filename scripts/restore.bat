@echo off
chcp 936 >nul
setlocal EnableExtensions
title Blog.Fu - Restore SQLite
cd /d "%~dp0.."
set "ROOT=%CD%"
set "DB=%ROOT%\Blog.Fu.API-main\Blog.Fu.API\blog.db"

if "%~1"=="" (
  echo 用法：scripts\restore.bat ^<备份目录^>
  echo 例如：scripts\restore.bat backups\20261210-215700
  exit /b 1
)
if not exist "%~1\blog.db" (
  echo [错误] 备份目录中没有 blog.db：%~1
  exit /b 1
)

echo ============================================================
echo   警告：恢复会覆盖当前数据库 %DB%
echo   请确认 API 已停止（scripts\stop.bat）。
echo ============================================================
choice /C YN /M "继续恢复"
if errorlevel 2 exit /b 0

if exist "%DB%" copy /Y "%DB%" "%DB%.before-restore" >nul
copy /Y "%~1\blog.db" "%DB%" >nul
if exist "%~1\blog.db-wal" copy /Y "%~1\blog.db-wal" "%DB%-wal" >nul
if exist "%~1\blog.db-shm" copy /Y "%~1\blog.db-shm" "%DB%-shm" >nul

echo.
echo 恢复完成。原库已保留为 blog.db.before-restore
exit /b 0
