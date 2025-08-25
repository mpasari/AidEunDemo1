using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class MessageAttachment : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string FileName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string ContentType { get; set; } = string.Empty;
    
    public long FileSize { get; set; } = 0;
    
    [MaxLength(500)]
    public string? FilePath { get; set; }
    
    [MaxLength(500)]
    public string? Url { get; set; }
    
    public Guid ConversationMessageId { get; set; }
    public ConversationMessage ConversationMessage { get; set; } = null!;
    
    public Dictionary<string, object> Metadata { get; set; } = new();
}
