using AssistantDemo.Core.Entities;

namespace AssistantDemo.AI.Interfaces;

public interface IIntentService
{
    Task<IntentResult> ClassifyIntentAsync(string userInput, string tenantCode, Guid userId, ConversationContext? context = null);
    Task<bool> CacheIntentAsync(string userInput, IntentResult intent, string tenantCode);
    Task<IntentResult?> GetCachedIntentAsync(string userInput, string tenantCode);
    Task<List<IntentExample>> GetIntentExamplesAsync(string intentType);
    Task<bool> TrainIntentModelAsync(List<IntentTrainingData> trainingData);
    
    // Enhanced AI-driven intent matching
    Task<IntentResult> ClassifyIntentWithAIAsync(string userInput, string tenantCode, Guid userId, ConversationContext context);
    Task<List<ToolMatch>> IdentifyRelevantToolsAsync(string userInput, IntentResult intent, string tenantCode);
    Task<double> CalculateIntentConfidenceAsync(string userInput, IntentResult intent, ConversationContext context);
    
    // Conversation context management
    Task<ConversationContext> BuildConversationContextAsync(string tenantCode, Guid userId, int maxMessages = 50);
    Task<string> SummarizeConversationHistoryAsync(List<ConversationMessage> messages, int maxTokens = 1000);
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
    
    // Enhanced properties for AI-driven matching
    public List<ToolMatch> IdentifiedTools { get; init; } = new();
    public Dictionary<string, double> ToolConfidence { get; init; } = new();
    public string AIReasoning { get; init; } = string.Empty;
    public List<string> AlternativeIntents { get; init; } = new();
    public Dictionary<string, double> AlternativeConfidence { get; init; } = new();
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

public record ToolMatch
{
    public string ToolName { get; init; } = string.Empty;
    public string ToolId { get; init; } = string.Empty;
    public double RelevanceScore { get; init; }
    public string Reasoning { get; init; } = string.Empty;
    public Dictionary<string, object> SuggestedParameters { get; init; } = new();
    public bool IsExactMatch { get; init; }
    public List<string> AlternativeNames { get; init; } = new();
}

public record ConversationContext
{
    public Guid ConversationId { get; init; }
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public List<ConversationMessage> RecentMessages { get; init; } = new();
    public string SummarizedHistory { get; init; } = string.Empty;
    public Dictionary<string, object> ContextVariables { get; init; } = new();
    public List<string> AvailableTools { get; init; } = new();
    public DateTime LastActivity { get; init; }
    public int TotalMessages { get; init; }
    public int TokenCount { get; init; }
}
