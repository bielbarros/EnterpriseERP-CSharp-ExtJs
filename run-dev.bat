@echo off
chcp 65001 >nul
set ASPNETCORE_ENVIRONMENT=Development
set SCRIPT_DIR=%~dp0
dotnet run --project "%SCRIPT_DIR%src\Backend\Api\Api.csproj"
pause
