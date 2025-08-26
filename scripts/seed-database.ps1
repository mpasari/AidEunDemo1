param(
    [string]$ProjectPath = "src/AssistantDemo.Auth",
    [string]$ConnectionString = "Server=localhost,1433;Database=AssistantDemo;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true;"
)

Write-Host "Seeding database with initial data" -ForegroundColor Green

# Set environment variable for connection string
$env:ConnectionStrings__DefaultConnection = $ConnectionString

# Navigate to the Auth project (startup project)
Set-Location $ProjectPath

# Run the seeding process
Write-Host "`nRunning database seeder..." -ForegroundColor Yellow
dotnet run --project . --environment Development

if ($LASTEXITCODE -eq 0) {
    Write-Host "`nDatabase seeded successfully!" -ForegroundColor Green
} else {
    Write-Host "`nFailed to seed database!" -ForegroundColor Red
    exit 1
}

# Return to original directory
Set-Location ../..

Write-Host "`nDatabase seeding completed!" -ForegroundColor Green
