using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class ConversationMessage : BaseEntity
{
    [Required]
    public string Content { get; set; } = string.Empty;
    
    public MessageType Type { get; set; } = MessageType.User;
    
    public MessageRole Role { get; set; } = MessageRole.User;
    
    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;
    
    public Guid? ExecutionPlanId { get; set; }
    public ExecutionPlan? ExecutionPlan { get; set; }
    
    public List<MessageAttachment> Attachments { get; set; } = new();
    
    public Dictionary<string, object> Metadata { get; set; } = new();
    
    public int TokenCount { get; set; } = 0;
    
    public decimal? Cost { get; set; }
    
    public TimeSpan? ProcessingTime { get; set; }
}

public enum MessageType
{
    User,
    Assistant,
    System,
    Tool,
    Error
}

public enum MessageRole
{
    User,
    Assistant,
    System,
    Tool
}
