using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class Tool : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public ToolType Type { get; set; } = ToolType.API;
    
    public ToolStatus Status { get; set; } = ToolStatus.Active;
    
    [Required]
    [MaxLength(100)]
    public string Version { get; set; } = "1.0.0";
    
    [MaxLength(100)]
    public string? Author { get; set; }
    
    [MaxLength(500)]
    public string? DocumentationUrl { get; set; }
    
    public string Configuration { get; set; } = string.Empty; // JSON configuration
    
    public List<ToolFunction> Functions { get; set; } = new();
    
    public List<ToolEnvironment> ToolEnvironments { get; set; } = new();
    
    public List<ToolConfiguration> ToolConfigurations { get; set; } = new();
    
    public Dictionary<string, object> Metadata { get; set; } = new();
    
    public bool IsSystemTool { get; set; } = false;
    
    public bool IsMarketplaceTool { get; set; } = false;
    
    public decimal? Price { get; set; }
    
    public string? License { get; set; }
}

public enum ToolType
{
    MCP,
    API,
    Agent,
    Knowledge,
    Custom
}

public enum ToolStatus
{
    Active,
    Inactive,
    Deprecated,
    Beta,
    Experimental
}
