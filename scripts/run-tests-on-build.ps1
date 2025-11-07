Param(
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'

Write-Host '=== Running backend unit + integration + API tests, and frontend unit + integration tests ===' -ForegroundColor Cyan

# Backend tests
Write-Host "`n--- Backend: restore & build solution ---" -ForegroundColor Yellow
if (-not $SkipBuild) {
    dotnet restore ./Backend/Webbshop.sln
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    
    dotnet build ./Backend/Webbshop.sln -c Debug --no-restore
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}

Write-Host "`n--- Backend: run Unit Tests ---" -ForegroundColor Yellow
dotnet test ./Backend/Webshop.Core.UnitTests/Webshop.Core.UnitTests.csproj -c Debug --no-build --verbosity minimal
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet test ./Backend/Webshop.Api.UnitTests/Webshop.Api.UnitTests.csproj -c Debug --no-build --verbosity minimal
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet test ./Backend/Webshop.Infrastructure.UnitTests/Webshop.Infrastructure.UnitTests.csproj -c Debug --no-build --verbosity minimal
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "`n--- Backend: run Integration Tests ---" -ForegroundColor Yellow
dotnet test ./Backend/Webshop.Api.IntegrationTests/Webshop.Api.IntegrationTests.csproj -c Debug --no-build --verbosity minimal
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet test ./Backend/Webshop.Infrastructure.IntegrationTests/Webshop.Infrastructure.IntegrationTests.csproj -c Debug --no-build --verbosity minimal
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "`n--- Backend: run API Tests ---" -ForegroundColor Yellow
# API tests are part of integration tests for now
dotnet test ./Backend/Webshop.Api.IntegrationTests/Webshop.Api.IntegrationTests.csproj -c Debug --no-build --verbosity minimal
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

# Frontend tests
Write-Host "`n--- Frontend: install & run unit + component + integration tests ---" -ForegroundColor Yellow
Push-Location ./Frontend/web
try {
    if (-not (Test-Path node_modules)) {
        Write-Host 'Installing npm dependencies...' -ForegroundColor Gray
        npm install --no-fund --no-audit
        if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    }
    
    # Run unit + component + integration tests
    npm run test:all
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

} finally {
    Pop-Location
}

Write-Host "`n=== All mandatory build-time tests passed (E2E excluded) ===" -ForegroundColor Green
Write-Host "For release validation, run: .\scripts\run-e2e.ps1" -ForegroundColor Cyan
