using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class Message : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public string Role { get; set; } = "User"; // User, Assistant, System
    public string MessageType { get; set; } = "Text"; // Text, Image, File, etc.
    public string Status { get; set; } = "Sent"; // Sent, Delivered, Read, etc.
    public int Tokens { get; set; }
    public decimal Cost { get; set; }
    public double ProcessingTime { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
    public Guid? ParentMessageId { get; set; }
    public string? ThreadId { get; set; }
    public int SequenceNumber { get; set; }
    public bool IsEdited { get; set; }
    public DateTime? EditedAt { get; set; }
    public Guid? EditedBy { get; set; }
    
    // Navigation properties
    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Message? ParentMessage { get; set; }
    public User? EditedByUser { get; set; }
}
