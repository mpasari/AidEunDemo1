using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Application.DTOs;

/// <summary>
/// DTO for creating a new conversation
/// </summary>
public class CreateConversationRequest
{
    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public string? PersonaId { get; set; }
    
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// DTO for conversation response
/// </summary>
public class ConversationResponse
{
    public Guid Id { get; set; }
    
    public string Title { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public string Status { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime? LastActivityAt { get; set; }
    
    public string? PersonaId { get; set; }
    
    public string? PersonaName { get; set; }
    
    public int MessageCount { get; set; }
    
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// DTO for conversation message
/// </summary>
public class ConversationMessageResponse
{
    public Guid Id { get; set; }
    
    public Guid ConversationId { get; set; }
    
    public string Content { get; set; } = string.Empty;
    
    public string Role { get; set; } = string.Empty; // user, assistant, system, tool
    
    public string? ToolName { get; set; }
    
    public string? ToolResult { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// DTO for sending a message
/// </summary>
public class SendMessageRequest
{
    [Required]
    public Guid ConversationId { get; set; }
    
    [Required]
    [MaxLength(10000)]
    public string Content { get; set; } = string.Empty;
    
    public Dictionary<string, object>? Parameters { get; set; }
    
    public bool WaitForResponse { get; set; } = true;
}

/// <summary>
/// DTO for conversation summary
/// </summary>
public class ConversationSummaryResponse
{
    public Guid Id { get; set; }
    
    public string Title { get; set; } = string.Empty;
    
    public string Summary { get; set; } = string.Empty;
    
    public List<string> KeyTopics { get; set; } = new();
    
    public List<string> ToolsUsed { get; set; } = new();
    
    public DateTime LastActivityAt { get; set; }
    
    public int TotalMessages { get; set; }
    
    public double TotalCost { get; set; }
    
    public int TotalTokens { get; set; }
}
