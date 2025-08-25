# Test AI Service
# This script tests the AI service endpoints of the AssistantDemo.AI service

Write-Host "🤖 Testing AI Service" -ForegroundColor Green
Write-Host "=====================" -ForegroundColor Green

# Base URL for the AI service
$baseUrl = "https://localhost:5004"

# First, we need to authenticate to get a token
Write-Host "`n🔐 Authenticating to get token..." -ForegroundColor Yellow

try {
    $authBody = @{
        Username = "admin"
        Password = "password123"
        TenantCode = "SYSTEM"
        RememberMe = $false
    } | ConvertTo-Json

    $authResponse = Invoke-RestMethod -Uri "https://localhost:5002/api/auth/login" -Method Post -Body $authBody -ContentType "application/json" -SkipCertificateCheck

    if ($authResponse.Success) {
        $token = $authResponse.AccessToken
        Write-Host "✅ Authentication successful! Token obtained." -ForegroundColor Green
        
        $headers = @{
            "Authorization" = "Bearer $token"
            "Content-Type" = "application/json"
        }

        # Test 1: Health Check
        Write-Host "`n🏥 Testing Health Endpoint:" -ForegroundColor Yellow
        try {
            $healthResponse = Invoke-RestMethod -Uri "$baseUrl/health" -Method Get -Headers $headers -SkipCertificateCheck
            Write-Host "  ✅ Health check successful: $($healthResponse.status)" -ForegroundColor Green
        } catch {
            Write-Host "  ❌ Health check failed: $($_.Exception.Message)" -ForegroundColor Red
        }

        # Test 2: Intent Classification
        Write-Host "`n🎯 Testing Intent Classification:" -ForegroundColor Yellow
        
        $testInputs = @(
            "What is the weather like today?",
            "Summarize this document for me",
            "Send email to john@example.com",
            "How to cook pasta?"
        )

        foreach ($input in $testInputs) {
            try {
                Write-Host "  🔍 Testing input: '$input'" -ForegroundColor Gray
                
                $intentBody = @{
                    UserInput = $input
                    Context = @{}
                } | ConvertTo-Json

                $intentResponse = Invoke-RestMethod -Uri "$baseUrl/api/ai/intent/classify" -Method Post -Body $intentBody -Headers $headers -SkipCertificateCheck

                Write-Host "    ✅ Intent: $($intentResponse.IntentType) (Confidence: $($intentResponse.Confidence))" -ForegroundColor Green
                Write-Host "    📝 Reasoning: $($intentResponse.Reasoning)" -ForegroundColor Gray
                Write-Host "    🛠️  Suggested Tools: $($intentResponse.SuggestedTools -join ', ')" -ForegroundColor Gray
                Write-Host "    ⏱️  Estimated Time: $($intentResponse.EstimatedExecutionTime.TotalSeconds)s" -ForegroundColor Gray

            } catch {
                Write-Host "    ❌ Intent classification failed: $($_.Exception.Message)" -ForegroundColor Red
            }
        }

        # Test 3: Plan Generation
        Write-Host "`n📋 Testing Plan Generation:" -ForegroundColor Yellow
        
        try {
            $planBody = @{
                UserInput = "Search for latest AI news"
                Intent = @{
                    IntentType = "web_search"
                    Confidence = 0.9
                    Parameters = @{
                        query = "latest AI news"
                    }
                    SuggestedTools = @("web_search", "news_search")
                    Reasoning = "User wants to search for AI news"
                    RequiresHumanInput = $false
                    EstimatedExecutionTime = "00:00:15"
                }
                AvailableTools = @("web_search", "news_search", "result_formatter")
                Context = @{}
            } | ConvertTo-Json

            $planResponse = Invoke-RestMethod -Uri "$baseUrl/api/ai/plan/generate" -Method Post -Body $planBody -Headers $headers -SkipCertificateCheck

            Write-Host "  ✅ Plan generated successfully!" -ForegroundColor Green
            Write-Host "    📝 Plan Name: $($planResponse.Name)" -ForegroundColor Gray
            Write-Host "    🔢 Steps Count: $($planResponse.Steps.Count)" -ForegroundColor Gray
            Write-Host "    ⏱️  Estimated Time: $($planResponse.EstimatedExecutionTime.TotalSeconds)s" -ForegroundColor Gray
            Write-Host "    💰 Estimated Cost: $($planResponse.EstimatedCost)" -ForegroundColor Gray

            # Test 4: Plan Optimization
            Write-Host "`n⚡ Testing Plan Optimization:" -ForegroundColor Yellow
            
            $optimizeBody = @{
                Plan = $planResponse
                OptimizationOptions = @{
                    enable_parallel = $true
                    max_cost = 0.01
                }
            } | ConvertTo-Json

            $optimizedPlan = Invoke-RestMethod -Uri "$baseUrl/api/ai/plan/optimize" -Method Post -Body $optimizeBody -Headers $headers -SkipCertificateCheck

            Write-Host "  ✅ Plan optimized successfully!" -ForegroundColor Green
            Write-Host "    ⏱️  Optimized Time: $($optimizedPlan.EstimatedExecutionTime.TotalSeconds)s" -ForegroundColor Gray
            Write-Host "    💰 Optimized Cost: $($optimizedPlan.EstimatedCost)" -ForegroundColor Gray

            # Test 5: Plan Validation
            Write-Host "`n✅ Testing Plan Validation:" -ForegroundColor Yellow
            
            $validateBody = @{
                Plan = $optimizedPlan
            } | ConvertTo-Json

            $validationResult = Invoke-RestMethod -Uri "$baseUrl/api/ai/plan/validate" -Method Post -Body $validateBody -Headers $headers -SkipCertificateCheck

            Write-Host "  ✅ Plan validation completed!" -ForegroundColor Green
            Write-Host "    ✅ Is Valid: $($validationResult.IsValid)" -ForegroundColor Gray
            Write-Host "    ⏰ Validation Time: $($validationResult.ValidationTime)" -ForegroundColor Gray

            # Test 6: Full AI Processing
            Write-Host "`n🚀 Testing Full AI Processing:" -ForegroundColor Yellow
            
            $processBody = @{
                UserInput = "What is the latest news about artificial intelligence?"
                Context = @{
                    user_preference = "technical"
                    max_results = 5
                }
                AvailableTools = @("web_search", "news_search", "result_formatter")
                EnableCaching = $true
                Timeout = "00:02:00"
            } | ConvertTo-Json

            $aiResponse = Invoke-RestMethod -Uri "$baseUrl/api/ai/process" -Method Post -Body $processBody -Headers $headers -SkipCertificateCheck

            Write-Host "  ✅ AI processing completed!" -ForegroundColor Green
            Write-Host "    🎯 Intent: $($aiResponse.Intent.IntentType)" -ForegroundColor Gray
            Write-Host "    📋 Plan Generated: $($aiResponse.Plan -ne $null)" -ForegroundColor Gray
            Write-Host "    ⏱️  Processing Time: $($aiResponse.ProcessingTime.TotalMilliseconds)ms" -ForegroundColor Gray
            Write-Host "    💰 Total Cost: $($aiResponse.TotalCost)" -ForegroundColor Gray
            Write-Host "    💬 Response: $($aiResponse.Response.Substring(0, [Math]::Min(100, $aiResponse.Response.Length)))..." -ForegroundColor Gray

        } catch {
            Write-Host "  ❌ Plan generation/optimization failed: $($_.Exception.Message)" -ForegroundColor Red
        }

        # Test 7: Get Available Providers
        Write-Host "`n🔌 Testing Provider Management:" -ForegroundColor Yellow
        
        try {
            $providers = Invoke-RestMethod -Uri "$baseUrl/api/ai/providers" -Method Get -Headers $headers -SkipCertificateCheck

            Write-Host "  ✅ Providers retrieved successfully!" -ForegroundColor Green
            Write-Host "    🔢 Provider Count: $($providers.Count)" -ForegroundColor Gray
            
            foreach ($provider in $providers) {
                Write-Host "    🔌 $($provider.Name) ($($provider.Type)) - Available: $($provider.IsAvailable)" -ForegroundColor Gray
            }

        } catch {
            Write-Host "  ❌ Provider retrieval failed: $($_.Exception.Message)" -ForegroundColor Red
        }

        # Test 8: Get Intent Examples
        Write-Host "`n📚 Testing Intent Examples:" -ForegroundColor Yellow
        
        $intentTypes = @("web_search", "document_analysis", "tool_calling")
        
        foreach ($intentType in $intentTypes) {
            try {
                $examples = Invoke-RestMethod -Uri "$baseUrl/api/ai/intent/examples/$intentType" -Method Get -Headers $headers -SkipCertificateCheck

                Write-Host "  ✅ Examples for $intentType retrieved!" -ForegroundColor Green
                Write-Host "    📖 Example Count: $($examples.Count)" -ForegroundColor Gray
                
                foreach ($example in $examples) {
                    Write-Host "    💡 $($example.Example)" -ForegroundColor Gray
                }

            } catch {
                Write-Host "  ❌ Examples for $intentType failed: $($_.Exception.Message)" -ForegroundColor Red
            }
        }

    } else {
        Write-Host "❌ Authentication failed: $($authResponse.ErrorMessage)" -ForegroundColor Red
        return
    }

} catch {
    Write-Host "❌ Authentication error: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "💡 Make sure the Auth service is running on port 5002" -ForegroundColor Yellow
    return
}

Write-Host "`n🎉 AI Service Testing Complete!" -ForegroundColor Green
Write-Host "===============================" -ForegroundColor Green
Write-Host "`n💡 To start the AI service, run:" -ForegroundColor Yellow
Write-Host "   dotnet run --project src/AssistantDemo.AI" -ForegroundColor Cyan
Write-Host "`n🌐 Service will be available at: $baseUrl" -ForegroundColor Cyan
Write-Host "📚 Swagger documentation: $baseUrl/swagger" -ForegroundColor Cyan
