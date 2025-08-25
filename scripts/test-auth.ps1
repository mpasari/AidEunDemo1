# Test Authentication Service
# This script tests the authentication endpoints of the AssistantDemo.Auth service

Write-Host "🔐 Testing Authentication Service" -ForegroundColor Green
Write-Host "=================================" -ForegroundColor Green

# Base URL for the Auth service
$baseUrl = "https://localhost:5002"

# Test data
$testUsers = @(
    @{
        Username = "admin"
        Password = "password123"
        TenantCode = "SYSTEM"
        ExpectedRole = "SystemAdmin"
    },
    @{
        Username = "tenantadmin"
        Password = "password123"
        TenantCode = "DEMO"
        ExpectedRole = "TenantAdmin"
    },
    @{
        Username = "user"
        Password = "password123"
        TenantCode = "DEMO"
        ExpectedRole = "NormalUser"
    }
)

Write-Host "`n📋 Testing User Authentication:" -ForegroundColor Yellow

foreach ($user in $testUsers) {
    Write-Host "`n👤 Testing user: $($user.Username) in tenant: $($user.TenantCode)" -ForegroundColor Cyan
    
    try {
        # Test login
        $loginBody = @{
            Username = $user.Username
            Password = $user.Password
            TenantCode = $user.TenantCode
            RememberMe = $false
        } | ConvertTo-Json

        Write-Host "  🔑 Attempting login..." -ForegroundColor Gray
        
        $response = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method Post -Body $loginBody -ContentType "application/json" -SkipCertificateCheck
        
        if ($response.Success) {
            Write-Host "  ✅ Login successful!" -ForegroundColor Green
            Write-Host "  🎫 Access Token: $($response.AccessToken.Substring(0, 20))..." -ForegroundColor Gray
            Write-Host "  🔄 Refresh Token: $($response.RefreshToken.Substring(0, 20))..." -ForegroundColor Gray
            Write-Host "  ⏰ Expires: $($response.ExpiresAt)" -ForegroundColor Gray
            Write-Host "  👤 User: $($response.User.FirstName) $($response.User.LastName)" -ForegroundColor Gray
            Write-Host "  🏷️  Roles: $($response.Roles -join ', ')" -ForegroundColor Gray
            Write-Host "  🔐 Permissions: $($response.Permissions -join ', ')" -ForegroundColor Gray
            
            # Test token validation
            Write-Host "  🔍 Testing token validation..." -ForegroundColor Gray
            $headers = @{
                "Authorization" = "Bearer $($response.AccessToken)"
            }
            
            $validateResponse = Invoke-RestMethod -Uri "$baseUrl/api/auth/validate" -Method Get -Headers $headers -SkipCertificateCheck
            
            if ($validateResponse.valid) {
                Write-Host "  ✅ Token validation successful!" -ForegroundColor Green
            } else {
                Write-Host "  ❌ Token validation failed!" -ForegroundColor Red
            }
            
            # Test token refresh
            Write-Host "  🔄 Testing token refresh..." -ForegroundColor Gray
            $refreshBody = @{
                RefreshToken = $response.RefreshToken
            } | ConvertTo-Json
            
            $refreshResponse = Invoke-RestMethod -Uri "$baseUrl/api/auth/refresh" -Method Post -Body $refreshBody -ContentType "application/json" -SkipCertificateCheck
            
            if ($refreshResponse.Success) {
                Write-Host "  ✅ Token refresh successful!" -ForegroundColor Green
                Write-Host "  🎫 New Access Token: $($refreshResponse.AccessToken.Substring(0, 20))..." -ForegroundColor Gray
            } else {
                Write-Host "  ❌ Token refresh failed!" -ForegroundColor Red
            }
            
            # Test logout
            Write-Host "  🚪 Testing logout..." -ForegroundColor Gray
            $logoutBody = @{
                RefreshToken = $response.RefreshToken
            } | ConvertTo-Json
            
            $logoutResponse = Invoke-RestMethod -Uri "$baseUrl/api/auth/logout" -Method Post -Body $logoutBody -ContentType "application/json" -SkipCertificateCheck
            
            if ($logoutResponse.message -eq "Logout successful") {
                Write-Host "  ✅ Logout successful!" -ForegroundColor Green
            } else {
                Write-Host "  ❌ Logout failed!" -ForegroundColor Red
            }
            
        } else {
            Write-Host "  ❌ Login failed: $($response.ErrorMessage)" -ForegroundColor Red
        }
        
    } catch {
        Write-Host "  ❌ Error: $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host "`n🏥 Testing Health Endpoint:" -ForegroundColor Yellow

try {
    $healthResponse = Invoke-RestMethod -Uri "$baseUrl/health" -Method Get -SkipCertificateCheck
    Write-Host "  ✅ Health check successful: $($healthResponse.status)" -ForegroundColor Green
} catch {
    Write-Host "  ❌ Health check failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n📚 Testing Swagger Documentation:" -ForegroundColor Yellow

try {
    $swaggerResponse = Invoke-RestMethod -Uri "$baseUrl/swagger/v1/swagger.json" -Method Get -SkipCertificateCheck
    Write-Host "  ✅ Swagger documentation accessible" -ForegroundColor Green
    Write-Host "  📖 API Title: $($swaggerResponse.info.title)" -ForegroundColor Gray
    Write-Host "  🔗 API Version: $($swaggerResponse.info.version)" -ForegroundColor Gray
} catch {
    Write-Host "  ❌ Swagger documentation not accessible: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n🎉 Authentication Service Testing Complete!" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green
