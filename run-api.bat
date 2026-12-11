@echo off
dotnet restore
if errorlevel 1 exit /b 1
dotnet build
if errorlevel 1 exit /b 1
dotnet run
