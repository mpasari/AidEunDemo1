using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class WorkflowStep : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string StepType { get; set; } = string.Empty; // Action, Decision, Loop, etc.
    public int Order { get; set; }
    public Dictionary<string, object> Configuration { get; set; } = new();
    public Dictionary<string, object>? Conditions { get; set; }
    public Dictionary<string, object>? Actions { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsRequired { get; set; } = true;
    public int TimeoutSeconds { get; set; } = 300;
    public int RetryCount { get; set; } = 3;
    public int RetryDelaySeconds { get; set; } = 5;
    
    // Navigation properties
    public Guid WorkflowId { get; set; }
    public Workflow Workflow { get; set; } = null!;
    public Guid? ToolId { get; set; }
    public MCPTool? Tool { get; set; }
}
