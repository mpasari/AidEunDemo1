using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class ResponseCache : BaseEntity
{
    public string QueryHash { get; set; } = string.Empty;
    public string ResponseContent { get; set; } = string.Empty;
    public string ResponseType { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public double ProcessingTime { get; set; }
    public string LLMProvider { get; set; } = string.Empty;
    public string LLMModel { get; set; } = string.Empty;
    public int TokensUsed { get; set; }
    public decimal Cost { get; set; }
    public int HitCount { get; set; } = 1;
    public DateTime LastHitAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
    
    // Additional properties expected by Infrastructure
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}
