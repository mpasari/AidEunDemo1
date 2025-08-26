using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class PlanCache : BaseEntity
{
    public string IntentHash { get; set; } = string.Empty;
    public string IntentType { get; set; } = string.Empty;
    public string PlanDefinition { get; set; } = string.Empty;
    public string PlanHash { get; set; } = string.Empty;
    public string ExecutionStrategy { get; set; } = "Sequential";
    public int EstimatedSteps { get; set; }
    public double EstimatedExecutionTime { get; set; }
    public decimal EstimatedCost { get; set; }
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
