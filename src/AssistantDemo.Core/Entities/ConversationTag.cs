using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class ConversationTag : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string? Description { get; set; }
    
    public string? Color { get; set; }
    
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    
    public List<Conversation> Conversations { get; set; } = new();
}
