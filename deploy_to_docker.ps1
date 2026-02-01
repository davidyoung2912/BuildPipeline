$ErrorActionPreference = "Stop"

Write-Host "Starting Docker Deployment Workflow..." -ForegroundColor Cyan

# Define paths and names
$root = $PSScriptRoot
$mathServiceDir = Join-Path $root "MathMicroservice"
$costServiceDir = Join-Path $root "CostMicroservice"
$testDir = Join-Path $root "UnitTests"
$mathImageName = "mathmicroservice"
$costImageName = "costmicroservice"
$mathContainerName = "math_service_container"
$costContainerName = "cost_service_container"
$mathHostPort = 5006
$mathContainerPort = 8080
$costHostPort = 5222
$costContainerPort = 8080

# 1. Build and Test
Write-Host "Step 1: Building and Testing..." -ForegroundColor Yellow
# Reuse existing logic or simple commands
dotnet build $mathServiceDir
if ($LASTEXITCODE -ne 0) { throw "Math Build failed" }

dotnet build $costServiceDir
if ($LASTEXITCODE -ne 0) { throw "Cost Build failed" }

dotnet test $testDir
if ($LASTEXITCODE -ne 0) { throw "Tests failed" }

# 2. Docker Build
Write-Host "Step 2: Building Docker Images..." -ForegroundColor Yellow
docker build -t $mathImageName -f "$mathServiceDir\Dockerfile" "$mathServiceDir"
if ($LASTEXITCODE -ne 0) { throw "Math Docker build failed" }

docker build -t $costImageName -f "$costServiceDir\Dockerfile" "$root"
if ($LASTEXITCODE -ne 0) { throw "Cost Docker build failed" }

# 3. Docker Run
Write-Host "Step 3: Running Docker Containers..." -ForegroundColor Yellow
# Cleanup existing containers if any
if (docker ps -a -q -f name=$mathContainerName) {
    Write-Host "Removing existing math container..." -ForegroundColor DarkGray
    docker rm -f $mathContainerName
}
if (docker ps -a -q -f name=$costContainerName) {
    Write-Host "Removing existing cost container..." -ForegroundColor DarkGray
    docker rm -f $costContainerName
}

# Start Math service first
docker run -d -p "${mathHostPort}:${mathContainerPort}" --name $mathContainerName $mathImageName
if ($LASTEXITCODE -ne 0) { throw "Math Docker run failed" }

# Start Cost service (linking to Math service)
docker run -d -p "${costHostPort}:${costContainerPort}" --name $costContainerName --link ${mathContainerName}:mathservice -e "MathServiceUrl=http://mathservice:8080" $costImageName
if ($LASTEXITCODE -ne 0) { throw "Cost Docker run failed" }

# Wait for startup
Write-Host "Waiting for services to start..." -ForegroundColor DarkGray
Start-Sleep -Seconds 8

# 4. Verify
Write-Host "Step 4: Verifying Services..." -ForegroundColor Yellow
$mathBaseUrl = "http://localhost:$mathHostPort"
$costBaseUrl = "http://localhost:$costHostPort"
try {
    # Test Math Service
    $addResult = Invoke-RestMethod "$mathBaseUrl/Math/Add?a=10&b=20"
    $subResult = Invoke-RestMethod "$mathBaseUrl/Math/Subtract?a=100&b=50"
    $mulResult = Invoke-RestMethod "$mathBaseUrl/Math/Multiply?a=6&b=7"
    
    Write-Host "Math Service Tests:" -ForegroundColor Cyan
    Write-Host "  Add(10, 20) Result: $addResult"
    Write-Host "  Subtract(100, 50) Result: $subResult"
    Write-Host "  Multiply(6, 7) Result: $mulResult"

    if ($addResult -ne 30 -or $subResult -ne 50 -or $mulResult -ne 42) {
        throw "Math Service verification failed: Incorrect results."
    }
    
    # Test Cost Service
    $costResult = Invoke-RestMethod "$costBaseUrl/Cost/Calculate?width=10&length=5&costPerUnit=2.5"
    
    Write-Host "Cost Service Tests:" -ForegroundColor Cyan
    Write-Host "  Calculate(10, 5, 2.5) Result: $costResult"
    
    if ($costResult -ne 125) {
        throw "Cost Service verification failed: Expected 125, got $costResult"
    }
    
    Write-Host "All Verifications Successful!" -ForegroundColor Green
}
catch {
    Write-Host "Verification Failed: $_" -ForegroundColor Red
    # Get logs
    Write-Host "Math Service Logs:" -ForegroundColor Yellow
    docker logs $mathContainerName
    Write-Host "Cost Service Logs:" -ForegroundColor Yellow
    docker logs $costContainerName
    throw
}
finally {
    # 5. Cleanup
    Write-Host "Step 5: Cleaning up Docker Containers..." -ForegroundColor Yellow
    docker stop $costContainerName
    docker rm $costContainerName
    docker stop $mathContainerName
    docker rm $mathContainerName
    Write-Host "Containers removed." -ForegroundColor Green
}
