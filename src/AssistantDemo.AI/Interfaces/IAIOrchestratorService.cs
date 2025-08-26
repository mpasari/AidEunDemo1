using AssistantDemo.Core.Entities;

namespace AssistantDemo.AI.Interfaces;

public interface IAIOrchestratorService
{
    Task<AIResponse> ProcessUserInputAsync(string userInput, string tenantCode, Guid userId);
    Task<AIResponse> ContinueExecutionAsync(Guid executionId, string? humanInput = null);
    Task<ExecutionStatus> GetStatusAsync(Guid executionId);
    Task<bool> CancelExecutionAsync(Guid executionId);
    Task<List<AIResponse>> GetConversationHistoryAsync(string tenantCode, Guid userId, int limit = 50);
    
    // Enhanced orchestration features
    Task<AIResponse> ProcessUserInputWithContextAsync(string userInput, string tenantCode, Guid userId, ConversationContext context);
    Task<AIResponse> ProcessComplexRequestAsync(ComplexAIRequest request);
    Task<AIResponse> ExecuteMultiStepRequestAsync(MultiStepRequest request);
    
    // Conversation and context management
    Task<ConversationContext> CreateConversationContextAsync(string tenantCode, Guid userId);
    Task<ConversationContext> UpdateConversationContextAsync(Guid conversationId, Dictionary<string, object> updates);
    Task<string> SummarizeConversationAsync(Guid conversationId, int maxTokens = 1000);
    Task<bool> ArchiveConversationAsync(Guid conversationId);
    
    // Advanced execution control
    Task<ExecutionControlResult> PauseExecutionAsync(Guid executionId, string reason);
    Task<ExecutionControlResult> ResumeExecutionAsync(Guid executionId, Dictionary<string, object>? context = null);
    Task<ExecutionControlResult> ModifyExecutionAsync(Guid executionId, ExecutionModificationRequest modification);
    
    // Performance and analytics
    Task<OrchestrationMetrics> GetOrchestrationMetricsAsync(string tenantCode, Guid userId, DateTime startDate, DateTime endDate);
    Task<List<ExecutionInsight>> GetExecutionInsightsAsync(string tenantCode, Guid userId, int limit = 100);
    Task<OptimizationRecommendation> GetOptimizationRecommendationsAsync(string tenantCode, Guid userId);
    
    // Learning and adaptation
    Task<bool> LearnFromExecutionAsync(Guid executionId, ExecutionFeedback feedback);
    Task<bool> UpdateOrchestrationStrategyAsync(string tenantCode, Guid userId, OrchestrationStrategy strategy);
    Task<OrchestrationStrategy> GetCurrentStrategyAsync(string tenantCode, Guid userId);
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
    
    // Enhanced response properties
    public ConversationContext? ConversationContext { get; init; }
    public List<ExecutionInsight> Insights { get; init; } = new();
    public List<OptimizationSuggestion> Optimizations { get; init; } = new();
    public ExecutionMetrics? Metrics { get; init; }
    public string? NextStepSuggestion { get; init; }
    public bool IsPartialResponse { get; init; }
}

public record AIProcessingRequest
{
    public string UserInput { get; init; } = string.Empty;
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public Dictionary<string, object> Context { get; init; } = new();
    public List<string> AvailableTools { get; init; } = string.Empty;
    public bool EnableCaching { get; init; } = true;
    public TimeSpan Timeout { get; init; } = TimeSpan.FromMinutes(5);
    
    // Enhanced request properties
    public ConversationContext? ConversationContext { get; init; }
    public OrchestrationStrategy? Strategy { get; init; }
    public bool EnableLearning { get; init; } = true;
    public bool EnableOptimization { get; init; } = true;
    public Dictionary<string, object> Preferences { get; init; } = new();
}

public record ComplexAIRequest
{
    public string UserInput { get; init; } = string.Empty;
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public List<string> SubRequests { get; init; } = new();
    public Dictionary<string, object> Constraints { get; init; } = new();
    public ExecutionStrategy ExecutionStrategy { get; init; } = ExecutionStrategy.Sequential;
    public bool EnableParallelProcessing { get; init; } = true;
    public TimeSpan Timeout { get; init; } = TimeSpan.FromMinutes(10);
}

public record MultiStepRequest
{
    public string UserInput { get; init; } = string.Empty;
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public List<RequestStep> Steps { get; init; } = new();
    public Dictionary<string, object> SharedContext { get; init; } = new();
    public bool EnableStepValidation { get; init; } = true;
    public bool EnableRollback { get; init; } = true;
}

public record RequestStep
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Input { get; init; } = string.Empty;
    public Dictionary<string, object> Parameters { get; init; } = new();
    public List<string> Dependencies { get; init; } = new();
    public bool IsRequired { get; init; } = true;
    public TimeSpan Timeout { get; init; }
}

public record ExecutionControlResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public ExecutionStatus NewStatus { get; init; }
    public DateTime Timestamp { get; init; }
    public Dictionary<string, object> Context { get; init; } = new();
    public List<string> Warnings { get; init; } = new();
}

public record ExecutionModificationRequest
{
    public Guid ExecutionId { get; init; }
    public ExecutionModificationType Type { get; init; }
    public Dictionary<string, object> Parameters { get; init; } = new();
    public string? Reason { get; init; }
    public bool ValidateBeforeApply { get; init; } = true;
}

public record OrchestrationMetrics
{
    public DateTime PeriodStart { get; init; }
    public DateTime PeriodEnd { get; init; }
    public int TotalRequests { get; init; }
    public int SuccessfulRequests { get; init; }
    public int FailedRequests { get; init; }
    public double AverageResponseTime { get; init; }
    public double AverageCost { get; init; }
    public int TotalTokens { get; init; }
    public Dictionary<string, int> IntentDistribution { get; init; } = new();
    public Dictionary<string, double> ToolUsage { get; init; } = new();
    public List<PerformanceTrend> Trends { get; init; } = new();
}

public record PerformanceTrend
{
    public DateTime Date { get; init; }
    public int RequestCount { get; init; }
    public double AverageResponseTime { get; init; }
    public double SuccessRate { get; init; }
    public double AverageCost { get; init; }
}

public record ExecutionInsight
{
    public Guid ExecutionId { get; init; }
    public string InsightType { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public double Confidence { get; init; }
    public Dictionary<string, object> Data { get; init; } = new();
    public DateTime GeneratedAt { get; init; }
    public string? Recommendation { get; init; }
}

public record OptimizationSuggestion
{
    public string SuggestionType { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public double ImpactScore { get; init; }
    public string? Implementation { get; init; }
    public Dictionary<string, object> ExpectedBenefits { get; init; } = new();
    public bool RequiresUserApproval { get; init; }
}

public record OptimizationRecommendation
{
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public DateTime GeneratedAt { get; init; }
    public List<OptimizationSuggestion> Suggestions { get; init; } = new();
    public Dictionary<string, object> Metrics { get; init; } = new();
    public string Summary { get; init; } = string.Empty;
    public double OverallImpact { get; init; }
}

public record ExecutionFeedback
{
    public Guid ExecutionId { get; init; }
    public string UserId { get; init; } = string.Empty;
    public double SatisfactionScore { get; init; }
    public string? Feedback { get; init; }
    public List<string> Tags { get; init; } = new();
    public Dictionary<string, object> Context { get; init; } = new();
    public DateTime ProvidedAt { get; init; }
}

public record OrchestrationStrategy
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Dictionary<string, object> Configuration { get; init; } = new();
    public List<string> EnabledFeatures { get; init; } = new();
    public Dictionary<string, object> Thresholds { get; init; } = new();
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime LastUpdated { get; init; }
}

public enum ExecutionModificationType
{
    AddStep,
    RemoveStep,
    ModifyStep,
    ChangeOrder,
    UpdateParameters,
    SetTimeout,
    ChangeStrategy
}
