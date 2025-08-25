using AssistantDemo.Core.Entities;

namespace AssistantDemo.AI.Interfaces;

public interface IAIOrchestratorService
{
    Task<AIResponse> ProcessUserInputAsync(string userInput, string tenantCode, Guid userId);
    Task<AIResponse> ContinueExecutionAsync(Guid executionId, string? humanInput = null);
    Task<ExecutionStatus> GetStatusAsync(Guid executionId);
    Task<bool> CancelExecutionAsync(Guid executionId);
    Task<List<AIResponse>> GetConversationHistoryAsync(string tenantCode, Guid userId, int limit = 50);
}

public record AIResponse
{
    public Guid ResponseId { get; init; }
    public string UserInput { get; init; } = string.Empty;
    public IntentResult Intent { get; init; } = new();
    public ExecutionPlan? Plan { get; init; }
    public ExecutionResult? ExecutionResult { get; init; }
    public string Response { get; init; } = string.Empty;
    public List<string> SuggestedActions { get; init; } = new();
    public bool RequiresHumanInput { get; init; }
    public string? HumanInputPrompt { get; init; }
    public DateTime CreatedAt { get; init; }
    public TimeSpan ProcessingTime { get; init; }
    public double TotalCost { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record AIProcessingRequest
{
    public string UserInput { get; init; } = string.Empty;
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public Dictionary<string, object> Context { get; init; } = new();
    public List<string> AvailableTools { get; init; } = new();
    public bool EnableCaching { get; init; } = true;
    public TimeSpan Timeout { get; init; } = TimeSpan.FromMinutes(5);
}
