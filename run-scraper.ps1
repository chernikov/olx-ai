# OLX Scraper - Launch Script
# Usage: .\run-scraper.ps1 [-Pages 3] [-Url "https://..."]

param(
    [int]$Pages = 3,
    [string]$Url = "https://www.olx.ua/uk/nedvizhimost/kvartiry/ivano-frankovsk/?currency=UAH"
)

$ErrorActionPreference = "Stop"
$projectRoot = $PSScriptRoot
$logsDir     = "$projectRoot\logs"

# Ensure logs dir exists
New-Item -ItemType Directory -Force -Path $logsDir   | Out-Null

Write-Host "=== OLX Scraper ==" -ForegroundColor Cyan
Write-Host "Pages  : $Pages"
Write-Host "URL    : $Url"
Write-Host "Logs   : $logsDir"
Write-Host ""

# Set env vars for the runner
$env:OLX_START_URLS = $Url
$env:OLX_MAX_PAGES  = "$Pages"
$env:OLX_LOGS_DIR   = $logsDir

# Build
Write-Host "Building..." -ForegroundColor Yellow
dotnet build "$projectRoot\src\OLX.Runner\OLX.Runner.csproj" -c Release --nologo -v q
if ($LASTEXITCODE -ne 0) { Write-Error "Build failed"; exit 1 }

# Run
Write-Host "Running scraper..." -ForegroundColor Yellow
dotnet run --project "$projectRoot\src\OLX.Runner\OLX.Runner.csproj" -c Release --no-build

if ($LASTEXITCODE -ne 0) {
    Write-Host "Scraper exited with code $LASTEXITCODE" -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "Logs:" -ForegroundColor Green
if (Test-Path $logsDir) {
    Get-ChildItem $logsDir | Sort-Object LastWriteTime -Descending | Select-Object -First 3 |
        Format-Table Name, @{N="Size KB";E={[math]::Round($_.Length/1KB,1)}}, LastWriteTime
}
