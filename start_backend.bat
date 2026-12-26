@echo off
cd /d "%~dp0backend"
where dotnet >nul 2>nul
if errorlevel 1 (
  echo Install .NET 8 SDK first.
  pause
  exit /b 1
)
dotnet restore
if errorlevel 1 (
  pause
  exit /b 1
)
echo Open http://localhost:5000/swagger
dotnet run --launch-profile http
pause
