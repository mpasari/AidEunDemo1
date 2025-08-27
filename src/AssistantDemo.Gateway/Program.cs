using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.OpenApi.Models;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.Application.Interfaces;
using AssistantDemo.AI.Interfaces;
using AssistantDemo.AI.Services;
using AssistantDemo.AI.Models;
using AssistantDemo.Auth.Services;
using AssistantDemo.Caching.Services;
using AssistantDemo.Knowledge.Services;
using AssistantDemo.Tools.Services;
using AssistantDemo.Workflow.Services;
using AssistantDemo.Conversations.Services;
using AssistantDemo.Tenants.Services;
using AssistantDemo.Analytics.Services;
using AssistantDemo.Prompts.Services;
using AssistantDemo.Playground.Services;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Enterprise AI Assistant Gateway", 
        Version = "v1",
        Description = "Gateway service for the Enterprise AI Assistant system"
    });
});

// Configuration
builder.Services.Configure<AIModelConfiguration>(
    builder.Configuration.GetSection(AIModelConfiguration.SectionName));

builder.Services.Configure<SemanticKernelOptions>(
    builder.Configuration.GetSection(SemanticKernelOptions.SectionName));

builder.Services.Configure<CachingOptions>(
    builder.Configuration.GetSection(CachingOptions.SectionName));

builder.Services.Configure<OrchestrationOptions>(
    builder.Configuration.GetSection(OrchestrationOptions.SectionName));

// Core services
builder.Services.AddScoped<IAIModelRegistryService, AIModelRegistryService>();
builder.Services.AddScoped<ISemanticKernelOrchestrator, SemanticKernelOrchestratorService>();
builder.Services.AddScoped<IAIOrchestratorService, AIOrchestratorService>();
builder.Services.AddScoped<IAIRouterService, AIRouterService>();
builder.Services.AddScoped<IIntentService, IntentService>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<IExecutionService, ExecutionService>();

// Auth services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IUserService, UserService>();

// Caching services
builder.Services.AddScoped<ICachingService, CachingService>();
builder.Services.AddScoped<IRedisService, RedisService>();

// Knowledge services
builder.Services.AddScoped<IKnowledgeService, KnowledgeService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IVectorService, VectorService>();
builder.Services.AddScoped<ISearchService, SearchService>();

// Tool services
builder.Services.AddScoped<IToolService, ToolService>();
builder.Services.AddScoped<IMCPService, MCPService>();

// Workflow services
builder.Services.AddScoped<IWorkflowService, WorkflowService>();
builder.Services.AddScoped<IWorkflowEngine, WorkflowEngine>();

// Conversation services
builder.Services.AddScoped<IConversationService, ConversationService>();
builder.Services.AddScoped<IChatService, ChatService>();

// Tenant services
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<ITenantManager, TenantManager>();

// Analytics services
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Prompt services
builder.Services.AddScoped<IPromptService, PromptService>();
builder.Services.AddScoped<IPromptManager, PromptManager>();

// Playground services
builder.Services.AddScoped<IPlaygroundService, PlaygroundService>();
builder.Services.AddScoped<ITestingService, TestingService>();

// Health checks
builder.Services.AddHealthChecks()
    .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy())
    .ForwardToPrometheus();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Enterprise AI Assistant Gateway v1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at root
    });
}

// Prometheus metrics
app.UseMetricServer();
app.UseHttpMetrics();

// CORS
app.UseCors("AllowAll");

// Health checks
app.MapHealthChecks("/health");

// API endpoints
app.MapControllers();

// Root endpoint
app.MapGet("/", () => "Enterprise AI Assistant Gateway is running! 🚀");

app.Run();
