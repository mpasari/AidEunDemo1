using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Application.DTOs;

/// <summary>
/// DTO for creating a new persona
/// </summary>
public class CreatePersonaRequest
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string Industry { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = string.Empty;
    
    [MaxLength(2000)]
    public string? Background { get; set; }
    
    [MaxLength(1000)]
    public string? Goals { get; set; }
    
    [MaxLength(1000)]
    public string? Challenges { get; set; }
    
    public List<string> PreferredTools { get; set; } = new();
    
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// DTO for persona response
/// </summary>
public class PersonaResponse
{
    public Guid Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public string Industry { get; set; } = string.Empty;
    
    public string Role { get; set; } = string.Empty;
    
    public string? Background { get; set; }
    
    public string? Goals { get; set; }
    
    public string? Challenges { get; set; }
    
    public List<string> PreferredTools { get; set; } = new();
    
    public bool IsActive { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime? LastUsedAt { get; set; }
    
    public int UsageCount { get; set; }
    
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// DTO for persona usage statistics
/// </summary>
public class PersonaUsageStats
{
    public Guid PersonaId { get; set; }
    
    public string PersonaName { get; set; } = string.Empty;
    
    public int TotalConversations { get; set; }
    
    public int TotalMessages { get; set; }
    
    public double TotalCost { get; set; }
    
    public int TotalTokens { get; set; }
    
    public List<string> MostUsedTools { get; set; } = new();
    
    public List<string> CommonTopics { get; set; } = new();
    
    public DateTime LastUsedAt { get; set; }
    
    public double AverageConversationLength { get; set; }
}
