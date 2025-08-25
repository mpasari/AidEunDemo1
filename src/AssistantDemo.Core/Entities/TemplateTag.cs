using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class TemplateTag : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string? Description { get; set; }
    
    public string? Color { get; set; }
    
    public List<SystemTemplate> SystemTemplates { get; set; } = new();
    
    public List<TenantTemplate> TenantTemplates { get; set; } = new();
    
    public List<UserTemplate> UserTemplates { get; set; } = new();
}
