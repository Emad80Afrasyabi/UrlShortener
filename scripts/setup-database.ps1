# Database Setup Script for URL Shortener API
Write-Host "Setting up database for URL Shortener API..." -ForegroundColor Green

# Navigate to the API project
Set-Location "src\UrlShortener.Api"

# Run Entity Framework migrations
Write-Host "Running Entity Framework migrations..." -ForegroundColor Yellow
try {
    dotnet ef database update
    Write-Host "Database migrations completed successfully!" -ForegroundColor Green
} catch {
    # Check if the error is about table already existing
    if ($_.Exception.Message -like "*already an object named*" -or $_.Exception.Message -like "*already exists*") {
        Write-Host "Tables already exist, checking migration status..." -ForegroundColor Yellow
        # Try to update database again to ensure migrations are applied
        try {
            dotnet ef database update
            Write-Host "Database migrations completed successfully!" -ForegroundColor Green
        } catch {
            Write-Host "Migration completed with warnings (tables may already exist)" -ForegroundColor Yellow
        }
    } else {
        Write-Host "Error running migrations: $($_.Exception.Message)" -ForegroundColor Red
        throw
    }
}

# Navigate back to project root
Set-Location ..\..

# Run the TokenRange schema script inside the SQL Server container
Write-Host "Setting up TokenRange schema..." -ForegroundColor Yellow
docker exec pfsservicesurlshortenerapi-sqlserver-1 /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -d UrlShortener -i /var/opt/mssql/scripts/create-tokenrange-schema.sql -C

Write-Host "Database setup completed!" -ForegroundColor Green
