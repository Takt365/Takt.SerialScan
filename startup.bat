@echo off
setlocal EnableExtensions
cd /d "%~dp0"
dotnet watch --project src/Takt.Scan run
exit /b %ERRORLEVEL%
