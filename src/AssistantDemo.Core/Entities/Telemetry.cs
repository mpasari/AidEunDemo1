using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class Telemetry : BaseEntity
{
    public string EventType { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public string? SessionId { get; set; }
    public Guid? ConversationId { get; set; }
    public Guid? WorkflowId { get; set; }
    public Guid? ExecutionId { get; set; }
    public Guid? StepId { get; set; }
    public Guid? ToolId { get; set; }
    public string? LLMProvider { get; set; }
    public string? LLMModel { get; set; }
    public int TokensUsed { get; set; }
    public decimal Cost { get; set; }
    public double ProcessingTime { get; set; }
    public string Status { get; set; } = "Success";
    public string? ErrorMessage { get; set; }
    public string? ErrorCode { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
    public DateTime Timestamp { get; set; }
    
    // Navigation properties
    public Conversation? Conversation { get; set; }
    public Workflow? Workflow { get; set; }
    public ExecutionStep? Step { get; set; }
    public MCPTool? MCPTool { get; set; }

    // Additional properties expected by Infrastructure
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}
