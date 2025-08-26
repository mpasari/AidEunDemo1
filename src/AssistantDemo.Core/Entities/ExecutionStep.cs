using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class ExecutionStep : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string StepType { get; set; } = string.Empty; // Action, Decision, Loop, etc.
    public int Order { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Running, Completed, Failed, Skipped
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public double Duration { get; set; }
    public Dictionary<string, object>? Input { get; set; }
    public Dictionary<string, object>? Output { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ErrorCode { get; set; }
    public int RetryCount { get; set; }
    public int MaxRetries { get; set; } = 3;
    public int TokensUsed { get; set; }
    public decimal Cost { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
    
    // Navigation properties
    public Guid ExecutionId { get; set; }
    public WorkflowExecution Execution { get; set; } = null!;
    public Guid? WorkflowStepId { get; set; }
    public WorkflowStep? WorkflowStep { get; set; }
    public Guid? ToolId { get; set; }
    public MCPTool? Tool { get; set; }
}
