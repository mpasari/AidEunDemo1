using AssistantDemo.Core.Entities;

namespace AssistantDemo.AI.Interfaces;

public interface IExecutionService
{
    Task<ExecutionResult> ExecutePlanAsync(ExecutionPlan plan, string tenantCode, Guid userId);
    Task<ExecutionResult> ExecuteStepAsync(PlanStep step, ExecutionContext context);
    Task<bool> PauseExecutionAsync(Guid executionId);
    Task<bool> ResumeExecutionAsync(Guid executionId);
    Task<bool> CancelExecutionAsync(Guid executionId);
    Task<ExecutionStatus> GetExecutionStatusAsync(Guid executionId);
    Task<List<ExecutionResult>> GetExecutionHistoryAsync(string tenantCode, Guid userId, int limit = 100);
}

public record ExecutionContext
{
    public Guid ExecutionId { get; init; }
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public Dictionary<string, object> Variables { get; init; } = new();
    public Dictionary<string, object> Results { get; init; } = new();
    public List<string> Errors { get; init; } = new();
    public DateTime StartedAt { get; init; }
    public TimeSpan Timeout { get; init; }
}

public record ExecutionResult
{
    public Guid ExecutionId { get; init; }
    public ExecutionStatus Status { get; init; }
    public List<StepResult> StepResults { get; init; } = new();
    public object? FinalResult { get; init; }
    public List<string> Errors { get; init; } = new();
    public TimeSpan TotalExecutionTime { get; init; }
    public double TotalCost { get; init; }
    public DateTime CompletedAt { get; init; }
    public bool RequiresHumanInput { get; init; }
    public string? HumanInputPrompt { get; init; }
}

public record StepResult
{
    public Guid StepId { get; init; }
    public string StepName { get; init; } = string.Empty;
    public ExecutionStatus Status { get; init; }
    public object? Result { get; init; }
    public List<string> Errors { get; init; } = new();
    public TimeSpan ExecutionTime { get; init; }
    public double Cost { get; init; }
    public DateTime StartedAt { get; init; }
    public DateTime? CompletedAt { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public enum ExecutionStatus
{
    Pending,
    Running,
    Paused,
    Completed,
    Failed,
    Cancelled,
    WaitingForHumanInput
}
