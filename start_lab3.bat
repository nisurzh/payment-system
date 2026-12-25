@echo off
cd /d "%~dp0frontend"
where node >nul 2>&1
if errorlevel 1 (
  echo Install Node.js LTS from https://nodejs.org/
  pause
  exit /b 1
)
node -v
call npm -v
if errorlevel 1 goto failed
call npm install
if errorlevel 1 goto failed
echo Open http://127.0.0.1:5173/ after Vite starts.
call npm run dev
if errorlevel 1 goto failed
exit /b 0
:failed
echo Startup failed. Send the terminal output for troubleshooting.
pause
exit /b 1
