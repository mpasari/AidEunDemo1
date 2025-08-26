using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class Environment : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty; // DEV, STAGING, PROD
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public bool IsDefault { get; set; } = false;
    
    [MaxLength(100)]
    public string? BaseUrl { get; set; }
    
    public Dictionary<string, string> Configuration { get; set; } = new();
    
    public List<ToolEnvironment> ToolEnvironments { get; set; } = new();
    
    // Additional properties expected by Infrastructure
    public string DisplayName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
