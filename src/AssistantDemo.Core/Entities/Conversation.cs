using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class Conversation : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public ConversationState State { get; set; } = ConversationState.Active;
    
    public bool IsPinned { get; set; } = false;
    
    public bool IsFavorite { get; set; } = false;
    
    public DateTime? PinnedAt { get; set; }
    
    public DateTime? FavoritedAt { get; set; }
    
    public DateTime? ArchivedAt { get; set; }
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public Guid? FolderId { get; set; }
    public ConversationFolder? Folder { get; set; }
    
    public List<ConversationTag> ConversationTags { get; set; } = new();
    
    public List<ConversationMessage> Messages { get; set; } = new();
    
    public List<ExecutionPlan> ExecutionPlans { get; set; } = new();
    
    // Additional properties expected by Infrastructure
    public KnowledgeStore? KnowledgeStore { get; set; }
    
    // Additional properties expected by Infrastructure
    public ConversationStatus Status { get; set; }
    public ConversationType Type { get; set; }
    public bool IsArchived { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
    public DateTime? LastMessageAt { get; set; }
    public int MessageCount { get; set; }
    public int TotalTokens { get; set; }
    public double TotalCost { get; set; }
}

public enum ConversationState
{
    Active,
    Pinned,
    Favorite,
    Archived,
    Deleted
}

public enum ConversationStatus
{
    Active,
    Paused,
    Completed,
    Archived,
    Deleted
}

public enum ConversationType
{
    Chat,
    Task,
    Support,
    Training,
    Custom
}
