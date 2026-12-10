@echo off
chcp 936 >nul
setlocal EnableExtensions EnableDelayedExpansion
title Blog.Fu - Switch Database
cd /d "%~dp0.."
set "CONFIG=Blog.Fu.API-main\Blog.Fu.API\appsettings.local.json"

:menu
cls
echo ============================================================
echo   Blog.Fu 数据库切换
echo   配置文件: %CONFIG%
echo ============================================================
echo.
powershell -NoProfile -Command "if (Test-Path '%CONFIG%') { $c = Get-Content '%CONFIG%' -Raw | ConvertFrom-Json; Write-Host ('  当前驱动: ' + $c.UseSQL); $c.ConnectionStrings.PSObject.Properties | ForEach-Object { Write-Host ('  ' + $_.Name + ' = ' + $_.Value) } } else { Write-Host '  当前: 未设置本地覆盖（使用 appsettings.json / appsettings.Development.json）' }"
echo.
echo   1. 开发库  SQLite   blog.db
echo   2. 测试库  SQLite   blog-test.db
echo   3. 正式库  SQL Server（手动输入连接信息）
echo   4. 清除本地覆盖（恢复默认配置）
echo   0. 退出
echo.
set /p "choice=请选择 [0-4]: "

if "%choice%"=="1" goto :sqlite_dev
if "%choice%"=="2" goto :sqlite_test
if "%choice%"=="3" goto :sqlserver
if "%choice%"=="4" goto :reset
if "%choice%"=="0" exit /b 0
goto :menu

:sqlite_dev
call :write_sqlite "Data Source=blog.db;"
goto :done

:sqlite_test
call :write_sqlite "Data Source=blog-test.db;"
goto :done

:write_sqlite
powershell -NoProfile -Command "$obj = [ordered]@{ UseSQL='SQLite'; IsReadWriteSeparation=$false; ConnectionStrings=[ordered]@{ Default='%~1'; SQLite='%~1' } }; $json = $obj | ConvertTo-Json -Depth 5; [System.IO.File]::WriteAllText('%CONFIG%', $json, (New-Object System.Text.UTF8Encoding($false)))"
if errorlevel 1 (
  echo [失败] 写入配置失败。
) else (
  echo [完成] 已切换到 SQLite: %~1
)
exit /b 0

:sqlserver
echo.
echo 请输入 SQL Server 连接信息（直接回车使用方括号中的默认值）：
set /p "dbServer=服务器地址 [127.0.0.1]: "
if "%dbServer%"=="" set "dbServer=127.0.0.1"
set /p "dbName=数据库名 [blog]: "
if "%dbName%"=="" set "dbName=blog"
set /p "dbUser=用户名 [sa]: "
if "%dbUser%"=="" set "dbUser=sa"
set /p "dbPassword=密码: "
set "DB_SERVER=%dbServer%"
set "DB_NAME=%dbName%"
set "DB_USER=%dbUser%"
set "DB_PASSWORD=%dbPassword%"
powershell -NoProfile -Command "$cs = 'Data Source=' + $env:DB_SERVER + ';Initial Catalog=' + $env:DB_NAME + ';User ID=' + $env:DB_USER + ';Password=' + $env:DB_PASSWORD + ';TrustServerCertificate=true'; $obj = [ordered]@{ UseSQL='SQLServer'; IsReadWriteSeparation=$false; ConnectionStrings=[ordered]@{ Default=$cs; SQLServer=$cs } }; $json = $obj | ConvertTo-Json -Depth 5; [System.IO.File]::WriteAllText('%CONFIG%', $json, (New-Object System.Text.UTF8Encoding($false)))"
if errorlevel 1 (
  echo [失败] 写入配置失败。
) else (
  echo [完成] 已切换到 SQL Server: %dbServer% / %dbName%
  echo [提醒] 这是正式库，后续所有增删改都会直接影响真实数据。
)
goto :done

:reset
if exist "%CONFIG%" del /q "%CONFIG%"
echo.
echo [完成] 已删除本地覆盖配置，将使用 appsettings.json / appsettings.Development.json 的默认数据库。
goto :done

:done
echo.
echo 请重启 API 使配置生效：
echo   scripts\stop.bat 后重新执行 scripts\start-dev.bat 或对应启动脚本
pause
exit /b 0
