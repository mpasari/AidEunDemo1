using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class IntentCache : BaseEntity
{
    public string UserInput { get; set; } = string.Empty;
    public string UserInputHash { get; set; } = string.Empty;
    public string IntentType { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public Dictionary<string, object>? ExtractedSlots { get; set; }
    public double ProcessingTime { get; set; }
    public string LLMProvider { get; set; } = string.Empty;
    public string LLMModel { get; set; } = string.Empty;
    public int TokensUsed { get; set; }
    public decimal Cost { get; set; }
    public int HitCount { get; set; } = 1;
    public DateTime LastHitAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    
    // Additional properties expected by Infrastructure
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}
