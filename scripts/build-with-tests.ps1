$ErrorActionPreference = 'Stop'

Write-Host '=== Build with Tests - Running full test suite then building ===' -ForegroundColor Cyan

# 1) Run all tests (unit/integration/API/component)
Write-Host "`nStep 1: Running all tests..." -ForegroundColor Yellow
& "$PSScriptRoot\run-tests-on-build.ps1"
if ($LASTEXITCODE -ne 0) {
    Write-Error "Tests failed. Build aborted."
    exit $LASTEXITCODE
}

# 2) Build backend
Write-Host "`nStep 2: Building backend solution..." -ForegroundColor Yellow
dotnet build "$PSScriptRoot\..\Backend\Webbshop.sln" -c Debug
if ($LASTEXITCODE -ne 0) {
    Write-Error "Backend build failed."
    exit $LASTEXITCODE
}

# 3) Build frontend
Write-Host "`nStep 3: Building frontend (Vite)..." -ForegroundColor Yellow
Push-Location "$PSScriptRoot\..\Frontend\web"
try {
    if (-not (Test-Path node_modules)) {
        Write-Host 'Installing npm dependencies...' -ForegroundColor Gray
        npm install --no-fund --no-audit
        if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    }
    
    npm run build
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Frontend build failed."
        exit $LASTEXITCODE
    }
}
finally {
    Pop-Location
}

Write-Host "`n=== Build completed successfully with all tests passed ===" -ForegroundColor Green
Write-Host "`nNext steps:" -ForegroundColor Cyan
Write-Host "  - Start backend:  cd Backend\Webshop.Api && dotnet run --no-build" -ForegroundColor Gray
Write-Host "  - Start frontend: cd Frontend\web && npm run dev" -ForegroundColor Gray
Write-Host "  - Run E2E tests:  .\scripts\run-e2e.ps1" -ForegroundColor Gray
