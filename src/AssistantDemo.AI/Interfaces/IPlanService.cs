using AssistantDemo.Core.Entities;

namespace AssistantDemo.AI.Interfaces;

public interface IPlanService
{
    Task<ExecutionPlan> GeneratePlanAsync(string userInput, IntentResult intent, string tenantCode, Guid userId);
    Task<ExecutionPlan?> GetCachedPlanAsync(string userInput, string tenantCode);
    Task<bool> CachePlanAsync(string userInput, ExecutionPlan plan, string tenantCode);
    Task<ExecutionPlan> OptimizePlanAsync(ExecutionPlan plan);
    Task<bool> ValidatePlanAsync(ExecutionPlan plan);
    Task<List<ExecutionPlan>> GetSimilarPlansAsync(string userInput, string tenantCode);
}

public record PlanGenerationRequest
{
    public string UserInput { get; init; } = string.Empty;
    public IntentResult Intent { get; init; } = new();
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public List<string> AvailableTools { get; init; } = new();
    public Dictionary<string, object> Context { get; init; } = new();
}

public record PlanOptimizationResult
{
    public ExecutionPlan OptimizedPlan { get; init; } = new();
    public List<string> Optimizations { get; init; } = new();
    public TimeSpan EstimatedTimeReduction { get; init; }
    public double CostReduction { get; init; }
}
