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
    
    // Enhanced execution features
    Task<ExecutionResult> ExecuteStepWithConditionsAsync(PlanStep step, ExecutionContext context, Dictionary<string, object> conditions);
    Task<List<ExecutionResult>> ExecuteStepsInParallelAsync(List<PlanStep> steps, ExecutionContext context);
    Task<ExecutionResult> WaitForHumanInputAsync(Guid executionId, string prompt, TimeSpan timeout);
    Task<ExecutionResult> ResumeWithHumanInputAsync(Guid executionId, string humanInput);
    
    // Performance and monitoring
    Task<ExecutionMetrics> GetExecutionMetricsAsync(Guid executionId);
    Task<List<StepPerformance>> GetStepPerformanceAsync(Guid executionId);
    Task<ExecutionAnalytics> GetExecutionAnalyticsAsync(string tenantCode, Guid userId, DateTime startDate, DateTime endDate);
    
    // State management
    Task<ExecutionState> GetExecutionStateAsync(Guid executionId);
    Task<bool> SaveExecutionStateAsync(Guid executionId, ExecutionState state);
    Task<bool> RestoreExecutionStateAsync(Guid executionId);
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
    
    // Enhanced context properties
    public ConversationContext ConversationContext { get; init; } = new();
    public Dictionary<string, object> GlobalVariables { get; init; } = new();
    public List<string> ExecutedSteps { get; init; } = new();
    public Dictionary<string, object> StepResults { get; init; } = new();
    public ExecutionStrategy Strategy { get; init; } = ExecutionStrategy.Sequential;
    public bool EnableParallelExecution { get; init; } = true;
    public int MaxParallelSteps { get; init; } = 5;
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
    
    // Enhanced result properties
    public ExecutionMetrics Metrics { get; init; } = new();
    public Dictionary<string, object> Metadata { get; init; } = new();
    public List<string> Warnings { get; init; } = new();
    public ExecutionState State { get; init; } = new();
    public bool IsPartialResult { get; init; }
    public string? NextStepSuggestion { get; init; }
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
    
    // Enhanced step result properties
    public int TokensConsumed { get; init; }
    public Dictionary<string, object> InputParameters { get; init; } = new();
    public Dictionary<string, object> OutputParameters { get; init; } = new();
    public List<string> Warnings { get; init; } = new();
    public RetryInfo? RetryInfo { get; init; }
    public bool WasParallel { get; init; }
    public List<Guid> DependentSteps { get; init; } = new();
}

public enum ExecutionStatus
{
    Pending,
    Running,
    Paused,
    Completed,
    Failed,
    Cancelled,
    WaitingForHumanInput,
    WaitingForDependencies,
    Retrying,
    Skipped
}

public record ExecutionMetrics
{
    public int TotalSteps { get; init; }
    public int CompletedSteps { get; init; }
    public int FailedSteps { get; init; }
    public int SkippedSteps { get; init; }
    public int RetriedSteps { get; init; }
    public TimeSpan TotalExecutionTime { get; init; }
    public double TotalCost { get; init; }
    public int TotalTokens { get; init; }
    public double AverageStepTime { get; init; }
    public double SuccessRate { get; init; }
    public Dictionary<string, object> CustomMetrics { get; init; } = new();
}

public record StepPerformance
{
    public Guid StepId { get; init; }
    public string StepName { get; init; } = string.Empty;
    public TimeSpan AverageExecutionTime { get; init; }
    public double AverageCost { get; init; }
    public int AverageTokens { get; init; }
    public double SuccessRate { get; init; }
    public int TotalExecutions { get; init; }
    public List<TimeSpan> ExecutionTimes { get; init; } = new();
    public List<double> Costs { get; init; } = new();
    public List<int> TokenCounts { get; init; } = new();
}

public record ExecutionAnalytics
{
    public DateTime PeriodStart { get; init; }
    public DateTime PeriodEnd { get; init; }
    public int TotalExecutions { get; init; }
    public double AverageExecutionTime { get; init; }
    public double AverageCost { get; init; }
    public double TotalCost { get; init; }
    public int TotalTokens { get; init; }
    public Dictionary<string, int> IntentDistribution { get; init; } = new();
    public Dictionary<string, double> ToolUsage { get; init; } = new();
    public List<ExecutionTrend> Trends { get; init; } = new();
}

public record ExecutionTrend
{
    public DateTime Date { get; init; }
    public int ExecutionCount { get; init; }
    public double AverageExecutionTime { get; init; }
    public double AverageCost { get; init; }
    public double SuccessRate { get; init; }
}

public record ExecutionState
{
    public Guid ExecutionId { get; init; }
    public ExecutionStatus Status { get; init; }
    public Dictionary<string, object> Variables { get; init; } = new();
    public Dictionary<string, object> Results { get; init; } = new();
    public List<string> CompletedSteps { get; init; } = new();
    public List<string> PendingSteps { get; init; } = new();
    public List<string> FailedSteps { get; init; } = new();
    public Dictionary<string, object> StepStates { get; init; } = new();
    public DateTime LastUpdated { get; init; }
    public string? CheckpointData { get; init; }
}

public record RetryInfo
{
    public int AttemptNumber { get; init; }
    public int MaxAttempts { get; init; }
    public TimeSpan RetryDelay { get; init; }
    public string? LastError { get; init; }
    public DateTime LastAttempt { get; init; }
}

public enum ExecutionStrategy
{
    Sequential,
    Parallel,
    Conditional,
    Mixed,
    StateMachine
}
