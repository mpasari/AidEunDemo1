param(
    [string]$ProjectPath = "src/AssistantDemo.Infrastructure",
    [string]$StartupProject = "src/AssistantDemo.Auth"
)

Write-Host "Updating database with Entity Framework Core migrations" -ForegroundColor Green

# Navigate to the Infrastructure project
Set-Location $ProjectPath

# List available migrations
Write-Host "`nAvailable migrations:" -ForegroundColor Cyan
dotnet ef migrations list --startup-project ../../$StartupProject

# Update the database
Write-Host "`nApplying migrations..." -ForegroundColor Yellow
dotnet ef database update --startup-project ../../$StartupProject

if ($LASTEXITCODE -eq 0) {
    Write-Host "`nDatabase updated successfully!" -ForegroundColor Green
    
    # Show migration status
    Write-Host "`nMigration status:" -ForegroundColor Cyan
    dotnet ef migrations list --startup-project ../../$StartupProject
    
} else {
    Write-Host "`nFailed to update database!" -ForegroundColor Red
    exit 1
}

# Return to original directory
Set-Location ../..
