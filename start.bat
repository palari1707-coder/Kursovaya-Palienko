@echo off
setlocal enabledelayedexpansion

REM --- Go to project root (where this .bat file is)
cd /d "%~dp0"

echo [1/3] Starting MySQL (Docker)...
docker compose up -d
if errorlevel 1 (
  echo Docker compose failed. Make sure Docker Desktop is running.
  exit /b 1
)

echo [2/3] Waiting for MySQL to be ready...
set MAX_TRIES=60
set /a TRY=0

:waitloop
set /a TRY+=1
docker compose exec -T db mysqladmin ping -h127.0.0.1 -uroot -prootpass --silent >nul 2>&1
if %errorlevel%==0 goto ready

if %TRY% GEQ %MAX_TRIES% (
  echo MySQL did not become ready in time.
  echo Try: docker compose logs db
  exit /b 1
)

timeout /t 2 >nul
goto waitloop

:ready
echo MySQL is ready.

echo [3/3] Starting WinForms app...
REM You need .NET SDK 8+ installed.
dotnet run --project "src\ConcertHallApp\ConcertHallApp.csproj"

endlocal
