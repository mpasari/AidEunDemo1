using AssistantDemo.Core.Entities;

namespace AssistantDemo.AI.Interfaces;

public interface IAIRouterService
{
    Task<LLMSelection> SelectLLMAsync(string useCase, string tenantCode, Dictionary<string, object> context);
    Task<List<LLMProvider>> GetAvailableProvidersAsync(string tenantCode);
    Task<bool> UpdateProviderStatusAsync(string providerId, bool isAvailable);
    Task<LLMContextHint> GetContextHintAsync(string useCase, string tenantCode);
    Task<bool> UpdateContextHintAsync(LLMContextHint hint);
}

public record LLMSelection
{
    public string ProviderId { get; init; } = string.Empty;
    public string ModelName { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public double Confidence { get; init; }
    public Dictionary<string, object> Configuration { get; init; } = new();
    public LLMContextHint ContextHint { get; init; } = new();
}

public record LLMProvider
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty; // OpenAI, Azure, Anthropic, etc.
    public bool IsAvailable { get; init; }
    public List<string> SupportedUseCases { get; init; } = new();
    public Dictionary<string, object> Capabilities { get; init; } = new();
    public double CostPerToken { get; init; }
    public TimeSpan AverageResponseTime { get; init; }
}

public record LLMContextHint
{
    public string UseCase { get; init; } = string.Empty;
    public string SystemPrompt { get; init; } = string.Empty;
    public List<string> Examples { get; init; } = new();
    public Dictionary<string, object> Parameters { get; init; } = new();
    public string TenantCode { get; init; } = string.Empty;
    public DateTime LastUpdated { get; init; }
    public double EffectivenessScore { get; init; }
}
