# Complete Startup Script for URL Shortener API
Write-Host "Starting URL Shortener API with database setup..." -ForegroundColor Green

# 1. Stop any existing containers
Write-Host "Stopping existing containers..." -ForegroundColor Yellow
docker compose down

# 2. Build and start services
Write-Host "Building and starting services..." -ForegroundColor Yellow
docker compose up -d --build

# 3. Wait for SQL Server to be ready
Write-Host "Waiting for SQL Server to be ready..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

# 4. Run the database setup script
Write-Host "Running database setup..." -ForegroundColor Yellow
.\scripts\setup-database.ps1

# 5. Check service status
Write-Host "Checking service status..." -ForegroundColor Yellow
docker compose ps

# 6. Test API health endpoint
Write-Host "Testing API health endpoint..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "http://localhost:5034/health" -Method GET -TimeoutSec 10
    Write-Host "API Health Check: $($response | ConvertTo-Json)" -ForegroundColor Green
} catch {
    Write-Host "API Health Check failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "Setup completed! Applications are running on:" -ForegroundColor Green
Write-Host "  - URL Shortener API: http://localhost:5034" -ForegroundColor Cyan
Write-Host "  - Swagger UI: http://localhost:5034/swagger" -ForegroundColor Cyan
Write-Host "  - Token Range Service: http://localhost:5035" -ForegroundColor Cyan
Write-Host "  - SQL Server: localhost:5432" -ForegroundColor Cyan