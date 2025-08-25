using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class ConversationFolder : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public Guid? ParentFolderId { get; set; }
    public ConversationFolder? ParentFolder { get; set; }
    
    public List<ConversationFolder> SubFolders { get; set; } = new();
    
    public List<Conversation> Conversations { get; set; } = new();
    
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public int SortOrder { get; set; } = 0;
    
    public string? Color { get; set; }
    
    public string? Icon { get; set; }
}
