param(
    [string]$MigrationName = "InitialCreate",
    [string]$InfrastructurePath = "src/AssistantDemo.Infrastructure",
    [string]$StartupProject = "src/AssistantDemo.Auth",
    [string]$ConnectionString = "Server=localhost,1433;Database=AssistantDemo;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true;"
)

Write-Host "Setting up complete database infrastructure" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green

# Step 1: Create migration
Write-Host "`nStep 1: Creating Entity Framework Core migration" -ForegroundColor Cyan
Write-Host "Migration Name: $MigrationName" -ForegroundColor White

Set-Location $InfrastructurePath

Write-Host "Generating migration..." -ForegroundColor Yellow
dotnet ef migrations add $MigrationName --startup-project ../../$StartupProject

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to create migration!" -ForegroundColor Red
    Set-Location ../..
    exit 1
}

Write-Host "Migration created successfully!" -ForegroundColor Green

# Step 2: Update database
Write-Host "`nStep 2: Applying migrations to database" -ForegroundColor Cyan

Write-Host "Applying migrations..." -ForegroundColor Yellow
dotnet ef database update --startup-project ../../$StartupProject

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to update database!" -ForegroundColor Red
    Set-Location ../..
    exit 1
}

Write-Host "Database updated successfully!" -ForegroundColor Green

# Step 3: Show migration status
Write-Host "`nStep 3: Migration status" -ForegroundColor Cyan
dotnet ef migrations list --startup-project ../../$StartupProject

# Return to original directory
Set-Location ../..

# Step 4: Seed database
Write-Host "`nStep 4: Seeding database with initial data" -ForegroundColor Cyan

# Set environment variable for connection string
$env:ConnectionStrings__DefaultConnection = $ConnectionString

# Navigate to the startup project
Set-Location $StartupProject

Write-Host "Running database seeder..." -ForegroundColor Yellow
dotnet run --project . --environment Development

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to seed database!" -ForegroundColor Red
    Set-Location ../..
    exit 1
}

Write-Host "Database seeded successfully!" -ForegroundColor Green

# Return to original directory
Set-Location ../..

Write-Host "`n=============================================" -ForegroundColor Green
Write-Host "Database setup completed successfully!" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green

Write-Host "`nNext steps:" -ForegroundColor Yellow
Write-Host "1. Verify database connection" -ForegroundColor White
Write-Host "2. Test application functionality" -ForegroundColor White
Write-Host "3. Run unit tests to ensure data layer works" -ForegroundColor White
