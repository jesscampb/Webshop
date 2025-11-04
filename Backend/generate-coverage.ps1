# Backend Code Coverage Report Generator
# This script runs all tests with coverage collection and generates an HTML report

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Backend Code Coverage Report" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Clean up old coverage data
Write-Host "Cleaning up old coverage data..." -ForegroundColor Yellow
if (Test-Path "TestResults") {
    Remove-Item -Path "TestResults" -Recurse -Force -ErrorAction SilentlyContinue
}
Write-Host "✓ Cleanup complete" -ForegroundColor Green
Write-Host ""

# Run tests with coverage collection
Write-Host "Running all tests with coverage collection..." -ForegroundColor Yellow
Write-Host "(This may take a minute...)" -ForegroundColor Gray
Write-Host ""

dotnet test Webbshop.sln `
    /p:CollectCoverage=true `
    /p:CoverletOutputFormat=cobertura `
    /p:CoverletOutput=../TestResults/ `
    /p:MergeWith=../TestResults/coverage.cobertura.xml `
    /p:Exclude="`[*.Tests`]*"

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "❌ Tests failed! Please fix failing tests before generating coverage report." -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "✓ All tests passed!" -ForegroundColor Green
Write-Host ""

# Generate HTML report
Write-Host "Generating HTML coverage report..." -ForegroundColor Yellow

reportgenerator `
    -reports:"TestResults/coverage.cobertura.xml" `
    -targetdir:"TestResults/CoverageReport" `
    -reporttypes:Html

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "❌ Failed to generate HTML report." -ForegroundColor Red
    exit 1
}

Write-Host "✓ HTML report generated" -ForegroundColor Green
Write-Host ""

# Display summary
Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Coverage Report Ready!" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Report location: TestResults\CoverageReport\index.html" -ForegroundColor White
Write-Host ""
Write-Host "Opening report in browser..." -ForegroundColor Yellow
Start-Sleep -Seconds 1

# Open report in default browser
Start-Process "TestResults\CoverageReport\index.html"

Write-Host ""
Write-Host "✓ Done!" -ForegroundColor Green
