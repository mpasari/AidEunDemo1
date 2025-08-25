using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class PlanStep : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public StepStatus Status { get; set; } = StepStatus.Pending;
    
    public StepType Type { get; set; } = StepType.ToolExecution;
    
    public int Order { get; set; } = 0;
    
    public Guid ExecutionPlanId { get; set; }
    public ExecutionPlan ExecutionPlan { get; set; } = null!;
    
    public Guid? ToolId { get; set; }
    public Tool? Tool { get; set; }
    
    public string? Input { get; set; } // JSON input for the step
    
    public string? Output { get; set; } // JSON output from the step
    
    public string? Error { get; set; } // Error message if step failed
    
    public Dictionary<string, object> Parameters { get; set; } = new();
    
    public Dictionary<string, object> Metadata { get; set; } = new();
    
    public DateTime? StartedAt { get; set; }
    
    public DateTime? CompletedAt { get; set; }
    
    public TimeSpan? ExecutionTime { get; set; }
    
    public decimal? Cost { get; set; }
    
    public int TokenCount { get; set; } = 0;
    
    public bool RequiresHumanInput { get; set; } = false;
    
    public string? HumanInputPrompt { get; set; }
    
    public string? HumanInput { get; set; }
    
    public DateTime? HumanInputReceivedAt { get; set; }
}

public enum StepStatus
{
    Pending,
    Ready,
    Executing,
    WaitingForHumanInput,
    Completed,
    Failed,
    Skipped,
    Cancelled
}

public enum StepType
{
    ToolExecution,
    HumanInput,
    Condition,
    Loop,
    Parallel,
    Sequential,
    StateTransition
}
