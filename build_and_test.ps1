$ErrorActionPreference = "Stop"

Write-Host "Starting Build and Test Process..." -ForegroundColor Cyan

# Define paths
$root = $PSScriptRoot
$mathServiceDir = Join-Path $root "MathMicroservice"
$costServiceDir = Join-Path $root "CostMicroservice"
$testDir = Join-Path $root "UnitTests"
$costTestDir = Join-Path $root "CostMicroservice.UnitTests"
$resultsDir = Join-Path $root "TestResults"
$reportDir = Join-Path $root "CoverageReport"
$toolsDir = Join-Path $root "tools"

# 1. Build
Write-Host "Building solutions..." -ForegroundColor Yellow
dotnet build $mathServiceDir
if ($LASTEXITCODE -ne 0) { throw "Math Build failed" }
dotnet build $costServiceDir
if ($LASTEXITCODE -ne 0) { throw "Cost Build failed" }

# 2. Run Tests with Coverage
Write-Host "Running Unit Tests with Code Coverage..." -ForegroundColor Yellow
# Clean previous results
if (Test-Path $resultsDir) { Remove-Item $resultsDir -Recurse -Force }
# Run Math tests
dotnet test $testDir --collect:"XPlat Code Coverage" --results-directory $resultsDir
if ($LASTEXITCODE -ne 0) { throw "Math Tests failed" }
# Run Cost tests
dotnet test $costTestDir --collect:"XPlat Code Coverage" --results-directory $resultsDir
if ($LASTEXITCODE -ne 0) { throw "Cost Tests failed" }

# 3. Generate Report
Write-Host "Generating Code Coverage Report..." -ForegroundColor Yellow

# Ensure reportgenerator is available
$reportGeneratorExe = Join-Path $toolsDir "reportgenerator.exe"
if (-not (Test-Path $reportGeneratorExe)) {
    Write-Host "Installing ReportGenerator tool locally..." -ForegroundColor Magenta
    dotnet tool install dotnet-reportgenerator-globaltool --tool-path $toolsDir
}

# Run report generator
$coverageFile = Join-Path $resultsDir "**\coverage.cobertura.xml"
& $reportGeneratorExe -reports:$coverageFile -targetdir:$reportDir -reporttypes:Html

Write-Host "Success! Report generated at: $reportDir\index.html" -ForegroundColor Green
Start-Process "$reportDir\index.html"
