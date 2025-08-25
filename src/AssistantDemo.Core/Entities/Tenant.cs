using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class Tenant : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string Code { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    [MaxLength(100)]
    public string? Domain { get; set; }
    
    public Dictionary<string, string> Settings { get; set; } = new();
    
    public List<User> Users { get; set; } = new();
    
    public List<ToolConfiguration> ToolConfigurations { get; set; } = new();
    
    public List<TenantTemplate> Templates { get; set; } = new();
    
    public List<Conversation> Conversations { get; set; } = new();
}
