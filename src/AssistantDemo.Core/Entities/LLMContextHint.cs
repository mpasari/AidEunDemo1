using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class LLMContextHint : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(500)]
    public string Content { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string Type { get; set; } = string.Empty; // Intent, Tool, Parameter, etc.
    
    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty; // WebSearch, DocumentAnalysis, ToolCalling, etc.
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public int Priority { get; set; } = 0;
    
    public bool IsActive { get; set; } = true;
    
    public Dictionary<string, object> Parameters { get; set; } = new();
    
    public List<TemplateContextHint> TemplateHints { get; set; } = new();
}

public class TemplateContextHint : BaseEntity
{
    public Guid TemplateId { get; set; }
    public BaseTemplate Template { get; set; } = null!;
    
    public Guid ContextHintId { get; set; }
    public LLMContextHint ContextHint { get; set; } = null!;
    
    public int Order { get; set; } = 0;
}
