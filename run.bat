@echo off
chcp 65001 >nul
set DOTNET21=%USERPROFILE%\.dotnet21\dotnet.exe
if not exist "%DOTNET21%" set DOTNET21=dotnet

echo Запуск SQL Server LocalDB...
sqllocaldb start MSSQLLocalDB

echo Запуск Backend API (http://localhost:5001)...
start "IceCreamShop.Api (port 5001)" cmd /k "cd /d %~dp0IceCreamShop.Api && "%DOTNET21%" run"

timeout /t 3 /nobreak >nul

echo Запуск Frontend Web (http://localhost:5000)...
start "IceCreamShop.Web (port 5000)" cmd /k "cd /d %~dp0IceCreamShop.Web && "%DOTNET21%" run"

timeout /t 3 /nobreak >nul
start http://localhost:5000/
