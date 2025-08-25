using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class ToolEnvironment : BaseEntity
{
    public Guid ToolId { get; set; }
    public Tool Tool { get; set; } = null!;
    
    public Guid EnvironmentId { get; set; }
    public Environment Environment { get; set; } = null!;
    
    [Required]
    [MaxLength(500)]
    public string BaseUrl { get; set; } = string.Empty;
    
    public string? ApiKey { get; set; }
    
    public string? Username { get; set; }
    
    public string? Password { get; set; }
    
    public string? Certificate { get; set; }
    
    public Dictionary<string, string> Headers { get; set; } = new();
    
    public Dictionary<string, string> Configuration { get; set; } = new();
    
    public bool IsActive { get; set; } = true;
    
    public int TimeoutSeconds { get; set; } = 30;
    
    public int RetryCount { get; set; } = 3;
    
    public Dictionary<string, object> Metadata { get; set; } = new();
}
