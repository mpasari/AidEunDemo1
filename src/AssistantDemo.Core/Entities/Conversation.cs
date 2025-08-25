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
    
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public Guid? FolderId { get; set; }
    public ConversationFolder? Folder { get; set; }
    
    public List<ConversationTag> ConversationTags { get; set; } = new();
    
    public List<ConversationMessage> Messages { get; set; } = new();
    
    public List<ExecutionPlan> ExecutionPlans { get; set; } = new();
}

public enum ConversationState
{
    Active,
    Pinned,
    Favorite,
    Archived,
    Deleted
}
