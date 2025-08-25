using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public abstract class BaseTemplate : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    public string Version { get; set; } = "1.0.0";
    
    public bool IsActive { get; set; } = true;
    
    public bool IsPublished { get; set; } = false;
    
    public DateTime? PublishedAt { get; set; }
    
    public string? PublishedBy { get; set; }
    
    public List<TemplateTag> Tags { get; set; } = new();
    
    public Dictionary<string, object> Parameters { get; set; } = new();
    
    public Dictionary<string, object> Metadata { get; set; } = new();
}
