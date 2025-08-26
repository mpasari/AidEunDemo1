using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class ToolFunction : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Endpoint { get; set; } = string.Empty;
    
    public string? InputSchema { get; set; } // JSON schema for input validation
    
    public string? OutputSchema { get; set; } // JSON schema for output validation
    
    public List<string> RequiredParameters { get; set; } = new();
    
    public List<string> OptionalParameters { get; set; } = new();
    
    public Dictionary<string, object> DefaultValues { get; set; } = new();
    
    public bool IsActive { get; set; } = true;
    
    public Guid ToolId { get; set; }
    public Tool Tool { get; set; } = null!;
    
    public List<ToolConfiguration> ToolConfigurations { get; set; } = new();
    
    public Dictionary<string, object> Metadata { get; set; } = new();
    
    // Additional properties expected by Infrastructure
    public string DisplayName { get; set; } = string.Empty;
    public string Parameters { get; set; } = string.Empty;
    public string ReturnType { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public int UsageCount { get; set; }
    public double SuccessRate { get; set; }
    public double AverageResponseTime { get; set; }
    public string Tags { get; set; } = string.Empty;
}
