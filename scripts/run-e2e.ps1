Param(
  [int]$BackendPort = 5275,
  [switch]$Headed
)

$ErrorActionPreference = 'Stop'

Write-Host '=== E2E Test Runner - Starting backend and running Playwright tests ===' -ForegroundColor Cyan

# Ensure backend is built
Write-Host "`n--- Building backend API ---" -ForegroundColor Yellow
dotnet build "$PSScriptRoot\..\Backend\Webbshop.sln" -c Debug
if ($LASTEXITCODE -ne 0) {
    Write-Error "Backend build failed."
    exit $LASTEXITCODE
}

# Start backend API
Write-Host "`n--- Starting backend API on port $BackendPort ---" -ForegroundColor Yellow
$backendProject = "$PSScriptRoot\..\Backend\Webshop.Api\Webshop.Api.csproj"
$backendProcess = Start-Process -FilePath dotnet -ArgumentList @('run','--project', $backendProject, '--no-build', '--urls', "http://localhost:$BackendPort") -PassThru -WindowStyle Hidden

function Wait-ForPort {
  param([int]$Port,[int]$TimeoutSeconds=30)
  $sw = [Diagnostics.Stopwatch]::StartNew()
  Write-Host "Waiting for backend to start on port $Port..." -ForegroundColor Gray
  while ($sw.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
    try {
      $client = New-Object System.Net.Sockets.TcpClient
      $async = $client.BeginConnect('127.0.0.1', $Port, $null, $null)
      $wait = $async.AsyncWaitHandle.WaitOne(500)
      if ($wait -and $client.Connected) { 
        $client.Close()
        Write-Host "Backend is ready!" -ForegroundColor Green
        return $true 
      }
      $client.Close()
    } catch {}
    Start-Sleep -Milliseconds 500
  }
  return $false
}

if (-not (Wait-ForPort -Port $BackendPort -TimeoutSeconds 60)) {
  Write-Error "Backend API did not start on port $BackendPort in time."
  if ($backendProcess -and !$backendProcess.HasExited) {
    Stop-Process -Id $backendProcess.Id -Force
  }
  exit 1
}

# Install frontend deps and run Playwright tests
Write-Host "`n--- Running Playwright E2E tests ---" -ForegroundColor Yellow
Push-Location "$PSScriptRoot\..\Frontend\web"
try {
  if (-not (Test-Path node_modules)) {
    Write-Host 'Installing npm dependencies...' -ForegroundColor Gray
    npm install --no-fund --no-audit
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
  }
  
  # Ensure Playwright browsers are installed
  Write-Host 'Ensuring Playwright browsers are installed...' -ForegroundColor Gray
  npx playwright install --with-deps chromium
  
  if ($Headed) {
    Write-Host 'Running E2E tests in headed mode...' -ForegroundColor Cyan
    npm run test:e2e:headed
  } else {
    Write-Host 'Running E2E tests in headless mode...' -ForegroundColor Cyan
    npm run test:e2e
  }
  
  $testExitCode = $LASTEXITCODE
}
finally {
  Pop-Location
  
  # Stop backend
  if ($backendProcess -and !$backendProcess.HasExited) {
    Write-Host "`n--- Stopping backend API ---" -ForegroundColor Yellow
    try { 
      Stop-Process -Id $backendProcess.Id -Force 
      Write-Host "Backend stopped." -ForegroundColor Gray
    } catch {
      Write-Warning "Could not stop backend process: $_"
    }
  }
}

if ($testExitCode -eq 0) {
  Write-Host "`n=== E2E tests completed successfully ===" -ForegroundColor Green
} else {
  Write-Error "E2E tests failed with exit code $testExitCode"
  exit $testExitCode
}
