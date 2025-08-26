param(
    [string]$MigrationName = "InitialCreate",
    [string]$ProjectPath = "src/AssistantDemo.Infrastructure"
)

Write-Host "Creating Entity Framework Core migration: $MigrationName" -ForegroundColor Green

# Navigate to the Infrastructure project
Set-Location $ProjectPath

# Create the migration
Write-Host "Generating migration..." -ForegroundColor Yellow
dotnet ef migrations add $MigrationName --startup-project ../../src/AssistantDemo.Auth

if ($LASTEXITCODE -eq 0) {
    Write-Host "Migration created successfully!" -ForegroundColor Green
    
    # Show the generated migration
    Write-Host "`nGenerated migration files:" -ForegroundColor Cyan
    Get-ChildItem -Path "Migrations" -Filter "*$MigrationName*" | ForEach-Object {
        Write-Host "  - $($_.Name)" -ForegroundColor White
    }
    
    Write-Host "`nTo apply the migration, run:" -ForegroundColor Yellow
    Write-Host "  dotnet ef database update --startup-project ../../src/AssistantDemo.Auth" -ForegroundColor White
    
} else {
    Write-Host "Failed to create migration!" -ForegroundColor Red
    exit 1
}

# Return to original directory
Set-Location ../..
