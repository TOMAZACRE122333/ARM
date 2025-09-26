@echo off
echo Building and Running ARM .NET MAUI Application...
echo.

echo Cleaning project...
dotnet clean

echo Restoring packages...
dotnet restore

echo Building project...
dotnet build

echo.
echo Running on Android...
dotnet build -t:Run -f net9.0-android

pause
