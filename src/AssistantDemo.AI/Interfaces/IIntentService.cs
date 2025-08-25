using AssistantDemo.Core.Entities;

namespace AssistantDemo.AI.Interfaces;

public interface IIntentService
{
    Task<IntentResult> ClassifyIntentAsync(string userInput, string tenantCode, Guid userId);
    Task<bool> CacheIntentAsync(string userInput, IntentResult intent, string tenantCode);
    Task<IntentResult?> GetCachedIntentAsync(string userInput, string tenantCode);
    Task<List<IntentExample>> GetIntentExamplesAsync(string intentType);
    Task<bool> TrainIntentModelAsync(List<IntentTrainingData> trainingData);
}

public record IntentResult
{
    public string IntentType { get; init; } = string.Empty; // web_search, document_analysis, tool_calling, mixed
    public double Confidence { get; init; }
    public Dictionary<string, object> Parameters { get; init; } = new();
    public List<string> SuggestedTools { get; init; } = new();
    public string Reasoning { get; init; } = string.Empty;
    public bool RequiresHumanInput { get; init; }
    public TimeSpan EstimatedExecutionTime { get; init; }
}

public record IntentExample
{
    public string IntentType { get; init; } = string.Empty;
    public string Example { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}

public record IntentTrainingData
{
    public string UserInput { get; init; } = string.Empty;
    public string ExpectedIntent { get; init; } = string.Empty;
    public Dictionary<string, object> ExpectedParameters { get; init; } = new();
    public string TenantCode { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}
