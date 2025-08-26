using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

/// <summary>
/// Entity for storing execution plans with analytics data
/// </summary>
public class ExecutionPlanEntity : BaseEntity
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    public string PlanDefinition { get; set; } = string.Empty;
    
    [Required]
    public Guid ConversationId { get; set; }
    
    [Required]
    public string IntentType { get; set; } = string.Empty;
    
    public double IntentConfidence { get; set; }
    
    [Required]
    public string Status { get; set; } = "Created";
    
    public DateTime? StartedAt { get; set; }
    
    public DateTime? CompletedAt { get; set; }
    
    public TimeSpan? TotalExecutionTime { get; set; }
    
    public double TotalCost { get; set; }
    
    public int TotalTokens { get; set; }
    
    public int TotalSteps { get; set; }
    
    public int CompletedSteps { get; set; }
    
    public int FailedSteps { get; set; }
    
    public int SkippedSteps { get; set; }
    
    public bool IsReusable { get; set; }
    
    public int ReuseCount { get; set; }
    
    public double SuccessRate { get; set; }
    
    public string? ErrorMessage { get; set; }
    
    public Dictionary<string, object> Metadata { get; set; } = new();
    
    // Navigation properties
    public virtual ConversationMessage Conversation { get; set; } = null!;
    public virtual ICollection<PlanStepEntity> Steps { get; set; } = new List<PlanStepEntity>();
    public virtual ICollection<ExecutionResultEntity> ExecutionResults { get; set; } = new List<ExecutionResultEntity>();
}

/// <summary>
/// Entity for storing individual plan steps with performance metrics
/// </summary>
public class PlanStepEntity : BaseEntity
{
    [Required]
    public Guid ExecutionPlanId { get; set; }
    
    [Required]
    public int Order { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
    public string Tool { get; set; } = string.Empty;
    
    public string Parameters { get; set; } = "{}"; // JSON string
    
    public string? Condition { get; set; }
    
    public bool CanExecuteInParallel { get; set; }
    
    public bool RequiresHumanInput { get; set; }
    
    public TimeSpan Timeout { get; set; }
    
    public int RetryCount { get; set; }
    
    public int ActualRetryCount { get; set; }
    
    [Required]
    public string Status { get; set; } = "Pending";
    
    public DateTime? StartedAt { get; set; }
    
    public DateTime? CompletedAt { get; set; }
    
    public TimeSpan? ExecutionTime { get; set; }
    
    public double Cost { get; set; }
    
    public int TokensConsumed { get; set; }
    
    public string? Result { get; set; }
    
    public string? Error { get; set; }
    
    public string? Metadata { get; set; } // JSON string
    
    // Navigation properties
    public virtual ExecutionPlanEntity ExecutionPlan { get; set; } = null!;
    public virtual ICollection<StepExecutionResultEntity> ExecutionResults { get; set; } = new List<StepExecutionResultEntity>();
}

/// <summary>
/// Entity for storing execution results with detailed analytics
/// </summary>
public class ExecutionResultEntity : BaseEntity
{
    [Required]
    public Guid ExecutionPlanId { get; set; }
    
    [Required]
    public string ExecutionId { get; set; } = string.Empty;
    
    [Required]
    public string Status { get; set; } = "Running";
    
    public DateTime StartedAt { get; set; }
    
    public DateTime? CompletedAt { get; set; }
    
    public TimeSpan? TotalExecutionTime { get; set; }
    
    public double TotalCost { get; set; }
    
    public int TotalTokens { get; set; }
    
    public string? FinalResult { get; set; }
    
    public string? Errors { get; set; } // JSON array string
    
    public bool RequiresHumanInput { get; set; }
    
    public string? HumanInputPrompt { get; set; }
    
    public string? HumanInputResponse { get; set; }
    
    public DateTime? HumanInputReceivedAt { get; set; }
    
    public string? Metadata { get; set; } // JSON string
    
    // Navigation properties
    public virtual ExecutionPlanEntity ExecutionPlan { get; set; } = null!;
    public virtual ICollection<StepExecutionResultEntity> StepResults { get; set; } = new List<StepExecutionResultEntity>();
}

/// <summary>
/// Entity for storing individual step execution results
/// </summary>
public class StepExecutionResultEntity : BaseEntity
{
    [Required]
    public Guid PlanStepId { get; set; }
    
    [Required]
    public Guid ExecutionResultId { get; set; }
    
    [Required]
    public string Status { get; set; } = "Running";
    
    public DateTime StartedAt { get; set; }
    
    public DateTime? CompletedAt { get; set; }
    
    public TimeSpan? ExecutionTime { get; set; }
    
    public double Cost { get; set; }
    
    public int TokensConsumed { get; set; }
    
    public string? Result { get; set; }
    
    public string? Error { get; set; }
    
    public int RetryAttempt { get; set; }
    
    public string? Metadata { get; set; } // JSON string
    
    // Navigation properties
    public virtual PlanStepEntity PlanStep { get; set; } = null!;
    public virtual ExecutionResultEntity ExecutionResult { get; set; } = null!;
}

/// <summary>
/// Entity for storing execution metrics and performance data
/// </summary>
public class ExecutionMetricsEntity : BaseEntity
{
    [Required]
    public string MetricName { get; set; } = string.Empty;
    
    [Required]
    public string MetricType { get; set; } = string.Empty; // "execution_time", "cost", "tokens", "success_rate"
    
    public string? MetricCategory { get; set; } // "intent", "tool", "plan", "overall"
    
    public string? MetricSubcategory { get; set; } // "web_search", "api_call", etc.
    
    public double Value { get; set; }
    
    public string? Unit { get; set; } // "ms", "dollars", "tokens", "percentage"
    
    public DateTime MetricDate { get; set; }
    
    public string? Metadata { get; set; } // JSON string with additional context
    
    // Navigation properties
    public virtual ExecutionPlanEntity? ExecutionPlan { get; set; }
    public virtual PlanStepEntity? PlanStep { get; set; }
}

/// <summary>
/// Entity for storing execution insights and learning data
/// </summary>
public class ExecutionInsightEntity : BaseEntity
{
    [Required]
    public string InsightType { get; set; } = string.Empty; // "optimization", "error_pattern", "performance_trend"
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    public string Severity { get; set; } = "Info"; // "Info", "Warning", "Error", "Critical"
    
    public string? Category { get; set; }
    
    public string? Subcategory { get; set; }
    
    public double Confidence { get; set; }
    
    public string? Recommendation { get; set; }
    
    public string? Impact { get; set; } // "Low", "Medium", "High"
    
    public string? Effort { get; set; } // "Low", "Medium", "High"
    
    public bool IsImplemented { get; set; }
    
    public DateTime? ImplementedAt { get; set; }
    
    public string? Metadata { get; set; } // JSON string
    
    // Navigation properties
    public virtual ExecutionPlanEntity? ExecutionPlan { get; set; }
    public virtual PlanStepEntity? PlanStep { get; set; }
}

/// <summary>
/// Entity for storing tool usage analytics
/// </summary>
public class ToolUsageAnalyticsEntity : BaseEntity
{
    [Required]
    public string ToolName { get; set; } = string.Empty;
    
    [Required]
    public string ToolCategory { get; set; } = string.Empty;
    
    public int TotalExecutions { get; set; }
    
    public int SuccessfulExecutions { get; set; }
    
    public int FailedExecutions { get; set; }
    
    public double SuccessRate { get; set; }
    
    public double AverageExecutionTime { get; set; }
    
    public double TotalCost { get; set; }
    
    public int TotalTokens { get; set; }
    
    public DateTime LastUsedAt { get; set; }
    
    public string? Metadata { get; set; } // JSON string
    
    // Navigation properties
    public virtual ICollection<PlanStepEntity> PlanSteps { get; set; } = new List<PlanStepEntity>();
}

/// <summary>
/// Entity for storing intent analytics and patterns
/// </summary>
public class IntentAnalyticsEntity : BaseEntity
{
    [Required]
    public string IntentType { get; set; } = string.Empty;
    
    public string? IntentSubtype { get; set; }
    
    public int TotalOccurrences { get; set; }
    
    public double AverageConfidence { get; set; }
    
    public double SuccessRate { get; set; }
    
    public double AverageExecutionTime { get; set; }
    
    public double AverageCost { get; set; }
    
    public int AverageTokens { get; set; }
    
    public DateTime LastOccurrence { get; set; }
    
    public string? CommonPatterns { get; set; } // JSON string
    
    public string? Metadata { get; set; } // JSON string
    
    // Navigation properties
    public virtual ICollection<ExecutionPlanEntity> ExecutionPlans { get; set; } = new List<ExecutionPlanEntity>();
}
