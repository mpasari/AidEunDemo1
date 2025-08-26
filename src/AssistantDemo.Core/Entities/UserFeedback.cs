using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class UserFeedback : BaseEntity
{
    public string FeedbackType { get; set; } = string.Empty;
    public double Rating { get; set; }
    public string? Comment { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Subcategory { get; set; }
    public string Severity { get; set; } = "Medium";
    public string Status { get; set; } = "Open";
    public string Priority { get; set; } = "Normal";
    public Guid? AssignedTo { get; set; }
    public string? Resolution { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public Guid? ResolvedBy { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
    
    // Additional properties expected by Infrastructure
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid? ConversationId { get; set; }
    public Guid? MessageId { get; set; }
    public Guid? WorkflowId { get; set; }
    public Guid? SystemPromptId { get; set; }
    public Guid? ToolId { get; set; }
    
    // Navigation properties
    public Conversation? Conversation { get; set; }
    public Message? Message { get; set; }
    public Workflow? Workflow { get; set; }
    public SystemPrompt? SystemPrompt { get; set; }
    public MCPTool? MCPTool { get; set; }
    public User? AssignedToUser { get; set; }
    public User? ResolvedByUser { get; set; }
}
