@echo off
REM Frontend Coverage Report Generator
REM This script runs all frontend tests with coverage and opens the HTML report

echo.
echo ========================================
echo  Frontend Code Coverage Report
echo ========================================
echo.

REM Clean up old coverage data
echo Cleaning up old coverage data...
if exist coverage rmdir /s /q coverage
echo Done!
echo.

REM Run unit tests with coverage
echo Running unit tests with coverage...
echo.
call npm run test:coverage

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo Unit tests failed! Please fix failing tests first.
    echo.
    pause
    exit /b %ERRORLEVEL%
)

echo.
echo Unit tests passed!
echo.

REM Run integration tests with coverage (separate report)
echo Running integration tests with coverage...
echo.
call npm run test:integration:coverage

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo Integration tests failed! Please fix failing tests first.
    echo.
    pause
    exit /b %ERRORLEVEL%
)

echo.
echo ========================================
echo  Coverage Report Ready!
echo ========================================
echo.
echo Report location: coverage\index.html
echo.
echo Opening report in browser...
echo.

REM Open report in browser
start "" "coverage\index.html"

echo Done!
echo.
pause
