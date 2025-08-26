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
    
    public List<Conversation> Conversations { get; set; } = new();
}
