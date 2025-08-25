using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class User : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? DisplayName { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public bool IsSystemUser { get; set; } = false;
    
    public DateTime? LastLoginAt { get; set; }
    
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    
    public List<UserRole> UserRoles { get; set; } = new();
    
    public List<Conversation> Conversations { get; set; } = new();
    
    public List<UserTemplate> Templates { get; set; } = new();
    
    public List<ConversationFolder> ConversationFolders { get; set; } = new();
}
