using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class CostTracking : BaseEntity
{
    public string ServiceName { get; set; } = string.Empty;
    public string OperationName { get; set; } = string.Empty;
    public string LLMProvider { get; set; } = string.Empty;
    public string LLMModel { get; set; } = string.Empty;
    public int TokensUsed { get; set; }
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public decimal CostPer1KInputTokens { get; set; }
    public decimal CostPer1KOutputTokens { get; set; }
    public decimal InputCost { get; set; }
    public decimal OutputCost { get; set; }
    public decimal TotalCost { get; set; }
    public string Currency { get; set; } = "USD";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public double ProcessingTime { get; set; }
    public string Status { get; set; } = "Success";
    public string? ErrorMessage { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
    public DateTime Timestamp { get; set; }
    
    // Additional properties expected by Infrastructure
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid? ConversationId { get; set; }
    public Guid? WorkflowId { get; set; }
    public Guid? ExecutionId { get; set; }
    public Guid? StepId { get; set; }
    public Guid? ToolId { get; set; }

    // Navigation properties
    public Conversation? Conversation { get; set; }
    public Workflow? Workflow { get; set; }
    public WorkflowExecution? Execution { get; set; }
    public ExecutionStep? Step { get; set; }
    public MCPTool? MCPTool { get; set; }
}
