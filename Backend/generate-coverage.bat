@echo off
REM Backend Coverage Report Generator
REM This script runs all tests with coverage and generates HTML report

echo.
echo ========================================
echo  Backend Code Coverage Report
echo ========================================
echo.

REM Clean up old coverage data
echo Cleaning up old coverage data...
if exist TestResults rmdir /s /q TestResults
echo Done!
echo.

REM Run tests with coverage
echo Running all tests with coverage collection...
echo (This may take a minute...)
echo.

dotnet test Webbshop.sln --collect:"XPlat Code Coverage" --results-directory:"TestResults"

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo Tests failed! Please fix failing tests first.
    echo.
    pause
    exit /b %ERRORLEVEL%
)

echo.
echo All tests passed!
echo.

REM Generate HTML report
echo Generating HTML coverage report...
reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:"TestResults/CoverageReport" -reporttypes:Html

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo Failed to generate report.
    echo.
    pause
    exit /b %ERRORLEVEL%
)

echo.
echo ========================================
echo  Coverage Report Ready!
echo ========================================
echo.
echo Report location: TestResults\CoverageReport\index.html
echo.
echo Opening report in browser...
echo.

REM Open report in browser
start "" "TestResults\CoverageReport\index.html"

echo Done!
echo.
pause
