using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class ExecutionPlan : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public PlanStatus Status { get; set; } = PlanStatus.Created;
    
    public PlanType Type { get; set; } = PlanType.Sequential;
    
    public string PlanDefinition { get; set; } = string.Empty; // JSON or YAML representation
    
    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;
    
    public List<PlanStep> Steps { get; set; } = new();
    
    public Dictionary<string, object> Parameters { get; set; } = new();
    
    public Dictionary<string, object> Results { get; set; } = new();
    
    public int TotalSteps { get; set; } = 0;
    
    public int CompletedSteps { get; set; } = 0;
    
    public int FailedSteps { get; set; } = 0;
    
    public TimeSpan? TotalExecutionTime { get; set; }
    
    public decimal? TotalCost { get; set; }
    
    public int TotalTokens { get; set; } = 0;
}

public enum PlanStatus
{
    Created,
    Validating,
    Ready,
    Executing,
    Paused,
    Completed,
    Failed,
    Cancelled
}

public enum PlanType
{
    Sequential,
    Parallel,
    HumanInTheLoop,
    StateMachine,
    Loop,
    Conditional,
    Mixed
}
