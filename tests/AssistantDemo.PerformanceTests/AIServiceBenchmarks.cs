using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using AssistantDemo.AI.Interfaces;
using AssistantDemo.AI.Services;
using AssistantDemo.AI.Models;
using AssistantDemo.Auth.Interfaces;
using AssistantDemo.Auth.Services;

namespace AssistantDemo.PerformanceTests;

[MemoryDiagnoser]
[SimpleJob]
public class AIServiceBenchmarks
{
    private IIntentService _intentService = null!;
    private IPlanService _planService = null!;
    private IAIRouterService _aiRouterService = null!;
    private IAIOrchestratorService _aiOrchestratorService = null!;
    private ServiceProvider _serviceProvider = null!;

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();
        
        // Configure services
        services.AddLogging(builder => builder.AddConsole());
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IIntentService, IntentService>();
        services.AddScoped<IPlanService, PlanService>();
        services.AddScoped<IAIRouterService, AIRouterService>();
        services.AddScoped<IExecutionService, MockExecutionService>();
        services.AddScoped<IAIOrchestratorService, AIOrchestratorService>();

        // Add configuration
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["Jwt:Key"] = "test-key-for-benchmarking-purposes-only",
                ["Jwt:Issuer"] = "test-issuer",
                ["Jwt:Audience"] = "test-audience",
                ["Jwt:Expiration"] = "60"
            })
            .Build();
        
        services.AddSingleton<IConfiguration>(configuration);
        
        _serviceProvider = services.BuildServiceProvider();
        
        _intentService = _serviceProvider.GetRequiredService<IIntentService>();
        _planService = _serviceProvider.GetRequiredService<IPlanService>();
        _aiRouterService = _serviceProvider.GetRequiredService<IAIRouterService>();
        _aiOrchestratorService = _serviceProvider.GetRequiredService<IAIOrchestratorService>();
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _serviceProvider?.Dispose();
    }

    [Benchmark]
    public async Task IntentClassification_WebSearch()
    {
        var request = new IntentClassificationRequest
        {
            UserInput = "Search for latest news about artificial intelligence",
            UserId = "benchmark-user",
            TenantId = "benchmark-tenant"
        };

        await _intentService.ClassifyIntentAsync(request);
    }

    [Benchmark]
    public async Task IntentClassification_DocumentAnalysis()
    {
        var request = new IntentClassificationRequest
        {
            UserInput = "Analyze this PDF document and extract key insights",
            UserId = "benchmark-user",
            TenantId = "benchmark-tenant"
        };

        await _intentService.ClassifyIntentAsync(request);
    }

    [Benchmark]
    public async Task IntentClassification_ToolCalling()
    {
        var request = new IntentClassificationRequest
        {
            UserInput = "Execute the weather API tool for New York",
            UserId = "benchmark-user",
            TenantId = "benchmark-tenant"
        };

        await _intentService.ClassifyIntentAsync(request);
    }

    [Benchmark]
    public async Task PlanGeneration_WebSearch()
    {
        var request = new PlanGenerationRequest
        {
            Intent = "WebSearch",
            UserInput = "Find information about machine learning trends",
            UserId = "benchmark-user",
            TenantId = "benchmark-tenant"
        };

        await _planService.GeneratePlanAsync(request);
    }

    [Benchmark]
    public async Task PlanGeneration_DocumentAnalysis()
    {
        var request = new PlanGenerationRequest
        {
            Intent = "DocumentAnalysis",
            UserInput = "Process and analyze this research paper",
            UserId = "benchmark-user",
            TenantId = "benchmark-tenant"
        };

        await _planService.GeneratePlanAsync(request);
    }

    [Benchmark]
    public async Task PlanGeneration_ToolCalling()
    {
        var request = new PlanGenerationRequest
        {
            Intent = "ToolCalling",
            UserInput = "Call the database query tool and format results",
            UserId = "benchmark-user",
            TenantId = "benchmark-tenant"
        };

        await _planService.GeneratePlanAsync(request);
    }

    [Benchmark]
    public async Task AIRouter_SelectProvider()
    {
        var request = new LLMSelectionRequest
        {
            UseCase = "Reasoning",
            Context = "Complex problem solving",
            PerformanceRequirement = "High",
            CostConstraint = "Medium"
        };

        await _aiRouterService.SelectLLMProviderAsync(request);
    }

    [Benchmark]
    public async Task FullAIProcessing_SimpleQuery()
    {
        var request = new ProcessInputRequest
        {
            UserInput = "What's the weather like?",
            UserId = "benchmark-user",
            TenantId = "benchmark-tenant"
        };

        await _aiOrchestratorService.ProcessInputAsync(request);
    }

    [Benchmark]
    public async Task FullAIProcessing_ComplexQuery()
    {
        var request = new ProcessInputRequest
        {
            UserInput = "Analyze the quarterly financial report, search for market trends, and generate a summary with recommendations",
            UserId = "benchmark-user",
            TenantId = "benchmark-tenant"
        };

        await _aiOrchestratorService.ProcessInputAsync(request);
    }
}

[MemoryDiagnoser]
[SimpleJob]
public class CachingBenchmarks
{
    private IIntentService _intentService = null!;
    private IPlanService _planService = null!;
    private ServiceProvider _serviceProvider = null!;

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddConsole());
        services.AddScoped<IIntentService, IntentService>();
        services.AddScoped<IPlanService, PlanService>();
        
        _serviceProvider = services.BuildServiceProvider();
        _intentService = _serviceProvider.GetRequiredService<IIntentService>();
        _planService = _serviceProvider.GetRequiredService<IPlanService>();
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _serviceProvider?.Dispose();
    }

    [Benchmark]
    public async Task IntentClassification_WithCaching()
    {
        var request = new IntentClassificationRequest
        {
            UserInput = "Search for AI news",
            UserId = "cache-test-user",
            TenantId = "cache-test-tenant"
        };

        // First call - should populate cache
        await _intentService.ClassifyIntentAsync(request);
        
        // Second call - should use cache
        await _intentService.ClassifyIntentAsync(request);
    }

    [Benchmark]
    public async Task PlanGeneration_WithCaching()
    {
        var request = new PlanGenerationRequest
        {
            Intent = "WebSearch",
            UserInput = "Find machine learning information",
            UserId = "cache-test-user",
            TenantId = "cache-test-tenant"
        };

        // First call - should populate cache
        await _planService.GeneratePlanAsync(request);
        
        // Second call - should use cache
        await _planService.GeneratePlanAsync(request);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var summary = BenchmarkRunner.Run<AIServiceBenchmarks>();
        var cachingSummary = BenchmarkRunner.Run<CachingBenchmarks>();
    }
}
