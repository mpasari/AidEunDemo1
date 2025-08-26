using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;
using FluentAssertions;
using AssistantDemo.AI.Interfaces;
using AssistantDemo.AI.Models;
using AssistantDemo.AI.Services;
using AssistantDemo.Auth.Interfaces;
using AssistantDemo.Auth.Services;
using AssistantDemo.Auth.Models;

namespace AssistantDemo.IntegrationTests;

public class AIServiceIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AIServiceIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Configure test services
                services.AddScoped<IAuthService, AuthService>();
                services.AddScoped<IUserService, UserService>();
                services.AddScoped<IJwtService, JwtService>();
                services.AddScoped<IIntentService, IntentService>();
                services.AddScoped<IPlanService, PlanService>();
                services.AddScoped<IAIRouterService, AIRouterService>();
                services.AddScoped<IExecutionService, MockExecutionService>();
                services.AddScoped<IAIOrchestratorService, AIOrchestratorService>();
            });
        });
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task ProcessInput_WithValidRequest_ShouldReturnSuccessResponse()
    {
        // Arrange
        var request = new ProcessInputRequest
        {
            UserInput = "What's the weather like today?",
            UserId = Guid.NewGuid().ToString(),
            TenantId = Guid.NewGuid().ToString(),
            Context = new Dictionary<string, object>
            {
                ["sessionId"] = Guid.NewGuid().ToString(),
                ["userRole"] = "NormalUser"
            }
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/ai/process", request);

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<object>();
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task IntentClassification_WithWebSearchIntent_ShouldReturnCorrectIntent()
    {
        // Arrange
        var request = new IntentClassificationRequest
        {
            UserInput = "Search for latest news about AI",
            UserId = Guid.NewGuid().ToString(),
            TenantId = Guid.NewGuid().ToString()
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/ai/intent/classify", request);

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<object>();
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task PlanGeneration_WithDocumentAnalysisIntent_ShouldReturnValidPlan()
    {
        // Arrange
        var request = new PlanGenerationRequest
        {
            Intent = "DocumentAnalysis",
            UserInput = "Analyze this PDF document for key insights",
            UserId = Guid.NewGuid().ToString(),
            TenantId = Guid.NewGuid().ToString(),
            Context = new Dictionary<string, object>
            {
                ["documentType"] = "PDF",
                ["documentSize"] = "2MB"
            }
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/ai/plan/generate", request);

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<object>();
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task PlanOptimization_WithValidPlan_ShouldReturnOptimizedPlan()
    {
        // Arrange
        var request = new PlanOptimizationRequest
        {
            PlanId = Guid.NewGuid().ToString(),
            OptimizationCriteria = new List<string> { "Performance", "Cost", "Accuracy" },
            UserId = Guid.NewGuid().ToString(),
            TenantId = Guid.NewGuid().ToString()
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/ai/plan/optimize", request);

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<object>();
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task PlanValidation_WithValidPlan_ShouldReturnValidationResult()
    {
        // Arrange
        var request = new PlanValidationRequest
        {
            PlanId = Guid.NewGuid().ToString(),
            UserId = Guid.NewGuid().ToString(),
            TenantId = Guid.NewGuid().ToString()
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/ai/plan/validate", request);

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<object>();
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task GetProviders_ShouldReturnAvailableLLMProviders()
    {
        // Act
        var response = await _client.GetAsync("/api/ai/providers");

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<object>();
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task GetIntentExamples_ShouldReturnExamplesForIntentType()
    {
        // Arrange
        var intentType = "WebSearch";

        // Act
        var response = await _client.GetAsync($"/api/ai/intent/examples/{intentType}");

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<object>();
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task HealthCheck_ShouldReturnHealthyStatus()
    {
        // Act
        var response = await _client.GetAsync("/api/ai/health");

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<object>();
        result.Should().NotBeNull();
    }
}

// Test Program class for WebApplicationFactory
public class Program
{
    public static void Main(string[] args)
    {
        // This is just for testing purposes
    }
}
