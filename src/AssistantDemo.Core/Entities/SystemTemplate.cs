using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class SystemTemplate : BaseTemplate
{
    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty; // Prompt, Workflow, Tool, etc.
    
    [Required]
    [MaxLength(50)]
    public string SubCategory { get; set; } = string.Empty; // Intent, Plan, Execution, etc.
    
    public bool IsRequired { get; set; } = false;
    
    public int Priority { get; set; } = 0;
    
    public List<TenantTemplate> TenantOverrides { get; set; } = new();
}
