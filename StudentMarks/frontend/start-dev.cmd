@echo off
title Student Marks UI (React)

rem Visual Studio runs this file when you press F5.
rem It uses Node.js from PATH. If Node.js is not
rem there, it uses the copy inside Visual Studio.

where npm >nul 2>nul
if not errorlevel 1 goto install

set "VSNODE="
set "SUB=MSBuild\Microsoft\VisualStudio\NodeJs"

for /d %%V in ("%ProgramFiles%\Microsoft Visual Studio\*") do (
  for /d %%E in ("%%V\*") do (
    if exist "%%E\%SUB%\npm.cmd" set "VSNODE=%%E\%SUB%"
  )
)

if not defined VSNODE goto nonode
set "PATH=%VSNODE%;%PATH%"

:install
if exist "node_modules\vite" goto start
echo Installing packages. This happens only once.
call npm install
if errorlevel 1 goto failed

:start
call npm run dev
if errorlevel 1 goto failed
exit /b 0

:nonode
echo Node.js was not found.
echo Install the LTS version from https://nodejs.org
echo then close Visual Studio and open it again.
pause
exit /b 1

:failed
echo.
echo The React page did not start. See the error above.
pause
exit /b 1
