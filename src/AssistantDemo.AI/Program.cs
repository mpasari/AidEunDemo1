using AssistantDemo.AI.Interfaces;
using AssistantDemo.AI.Services;
using AssistantDemo.AI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.Infrastructure.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? "YourSuperSecretKey123!@#");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"] ?? "AssistantDemo",
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"] ?? "AssistantDemo",
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Configure options
builder.Services.Configure<SemanticKernelOptions>(
    builder.Configuration.GetSection(SemanticKernelOptions.SectionName));
builder.Services.Configure<CachingOptions>(
    builder.Configuration.GetSection(CachingOptions.SectionName));
builder.Services.Configure<OrchestrationOptions>(
    builder.Configuration.GetSection(OrchestrationOptions.SectionName));
builder.Services.Configure<PerformanceOptions>(
    builder.Configuration.GetSection(PerformanceOptions.SectionName));
builder.Services.Configure<ConversationOptions>(
    builder.Configuration.GetSection(ConversationOptions.SectionName));
builder.Services.Configure<ToolManagementOptions>(
    builder.Configuration.GetSection(ToolManagementOptions.SectionName));
builder.Services.Configure<LearningOptions>(
    builder.Configuration.GetSection(LearningOptions.SectionName));

// Add caching
builder.Services.AddMemoryCache();
builder.Services.AddStackExchangeRedisCache(options =>
{
    var redisOptions = builder.Configuration.GetSection("Caching:Redis").Get<RedisOptions>();
    options.Configuration = redisOptions?.ConnectionString ?? "localhost:6379";
    options.InstanceName = redisOptions?.InstanceName ?? "AssistantDemo:";
});

// Register AI services
builder.Services.AddScoped<IIntentService, IntentService>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<IExecutionService, MockExecutionService>(); // TODO: Replace with real implementation
builder.Services.AddScoped<IAIRouterService, AIRouterService>();
builder.Services.AddScoped<IAIOrchestratorService, AIOrchestratorService>();

// Register the new Semantic Kernel orchestration service
builder.Services.AddScoped<ISemanticKernelOrchestrator, SemanticKernelOrchestratorService>();

// Register analytics repository
builder.Services.AddScoped<IExecutionAnalyticsRepository, ExecutionAnalyticsRepository>();

// Add health checks
builder.Services.AddHealthChecks()
    .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
