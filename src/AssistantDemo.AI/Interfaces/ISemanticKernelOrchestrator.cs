using Microsoft.SemanticKernel;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.AI.Interfaces;

/// <summary>
/// Enhanced AI orchestration service using Semantic Kernel for intelligent planning and execution
/// </summary>
public interface ISemanticKernelOrchestrator
{
    // Core orchestration
    Task<AIResponse> ProcessUserInputAsync(string userInput, string tenantCode, Guid userId);
    Task<AIResponse> ContinueExecutionAsync(Guid executionId, string? humanInput = null);
    Task<ExecutionStatus> GetStatusAsync(Guid executionId);
    Task<bool> CancelExecutionAsync(Guid executionId);
    
    // Advanced orchestration with Semantic Kernel
    Task<AIResponse> ProcessUserInputWithSemanticKernelAsync(string userInput, string tenantCode, Guid userId, ConversationContext? context = null);
    Task<ExecutionPlan> GenerateIntelligentPlanAsync(string userInput, IntentResult intent, string tenantCode, Guid userId, ConversationContext context);
    Task<ExecutionResult> ExecutePlanWithSemanticKernelAsync(ExecutionPlan plan, string tenantCode, Guid userId);
    
    // Semantic Kernel specific features
    Task<Kernel> GetOrCreateKernelAsync(string tenantCode, string? modelName = null);
    Task<bool> RegisterToolAsync(string tenantCode, string toolName, object toolInstance);
    Task<List<string>> GetAvailableToolsAsync(string tenantCode);
    Task<object?> InvokeToolAsync(string tenantCode, string toolName, Dictionary<string, object> parameters);
    
    // Conversation and context management
    Task<ConversationContext> BuildConversationContextAsync(string tenantCode, Guid userId, int maxMessages = 50);
    Task<string> SummarizeConversationWithAIAsync(List<ConversationMessage> messages, int maxTokens = 1000);
    Task<ConversationContext> UpdateConversationContextAsync(ConversationContext context, string newMessage, string role);
    
    // AI-driven intent classification and tool identification
    Task<IntentResult> ClassifyIntentWithSemanticKernelAsync(string userInput, string tenantCode, Guid userId, ConversationContext context);
    Task<List<ToolMatch>> IdentifyToolsWithSemanticKernelAsync(string userInput, IntentResult intent, string tenantCode);
    Task<double> CalculateIntentConfidenceWithAIAsync(string userInput, IntentResult intent, ConversationContext context);
    
    // Plan generation and optimization
    Task<ExecutionPlan> GeneratePlanWithSemanticKernelAsync(string userInput, IntentResult intent, string tenantCode, Guid userId, ConversationContext context);
    Task<ExecutionPlan> OptimizePlanWithAIAsync(ExecutionPlan plan, ExecutionContext context);
    Task<PlanValidationResult> ValidatePlanWithAIAsync(ExecutionPlan plan, ExecutionContext context);
    
    // Execution control and monitoring
    Task<ExecutionResult> ExecuteStepWithSemanticKernelAsync(PlanStep step, ExecutionContext context);
    Task<ExecutionResult> ExecuteStepsInParallelWithAIAsync(List<PlanStep> steps, ExecutionContext context);
    Task<ExecutionResult> HandleHumanInputAsync(Guid executionId, string prompt, TimeSpan timeout);
    
    // Performance tracking and analytics
    Task<ExecutionMetrics> TrackExecutionMetricsAsync(Guid executionId, StepResult stepResult);
    Task<ExecutionAnalytics> GenerateExecutionAnalyticsAsync(string tenantCode, Guid userId, DateTime startDate, DateTime endDate);
    Task<List<ExecutionInsight>> GenerateExecutionInsightsAsync(string tenantCode, Guid userId, int limit = 100);
    
    // Learning and adaptation
    Task<bool> LearnFromExecutionAsync(Guid executionId, ExecutionFeedback feedback);
    Task<bool> UpdateOrchestrationStrategyAsync(string tenantCode, Guid userId, OrchestrationStrategy strategy);
    Task<OrchestrationStrategy> GetCurrentStrategyAsync(string tenantCode, Guid userId);
    
    // Configuration and management
    Task<bool> ConfigureSemanticKernelAsync(string tenantCode, SemanticKernelConfiguration config);
    Task<SemanticKernelConfiguration> GetSemanticKernelConfigurationAsync(string tenantCode);
    Task<bool> TestSemanticKernelConnectionAsync(string tenantCode);
}

/// <summary>
/// Configuration for Semantic Kernel orchestration
/// </summary>
public record SemanticKernelConfiguration
{
    public string Provider { get; init; } = "OpenAI"; // OpenAI, AzureOpenAI, etc.
    public string ModelName { get; init; } = "gpt-4";
    public string? ApiKey { get; init; }
    public string? Endpoint { get; init; }
    public string? Organization { get; init; }
    public Dictionary<string, object> AdditionalSettings { get; init; } = new();
    public bool EnableMemory { get; init; } = true;
    public bool EnableCaching { get; init; } = true;
    public TimeSpan DefaultTimeout { get; init; } = TimeSpan.FromMinutes(5);
    public int MaxTokens { get; init; } = 4000;
    public double Temperature { get; init; } = 0.1;
    public List<string> EnabledPlugins { get; init; } = new();
    public Dictionary<string, object> PluginConfigurations { get; init; } = new();
}

/// <summary>
/// Enhanced execution context with Semantic Kernel support
/// </summary>
public record SemanticKernelExecutionContext : ExecutionContext
{
    public Kernel? Kernel { get; init; }
    public Dictionary<string, object> KernelVariables { get; init; } = new();
    public List<string> ExecutedFunctions { get; init; } = new();
    public Dictionary<string, object> FunctionResults { get; init; } = new();
    public List<string> KernelWarnings { get; init; } = new();
    public Dictionary<string, object> SemanticContext { get; init; } = new();
    public bool EnableSemanticCaching { get; init; } = true;
    public bool EnableFunctionChaining { get; init; } = true;
    public int MaxFunctionChainLength { get; init; } = 10;
}

/// <summary>
/// Enhanced step result with Semantic Kernel information
/// </summary>
public record SemanticKernelStepResult : StepResult
{
    public string? FunctionName { get; init; }
    public Dictionary<string, object> FunctionParameters { get; init; } = new();
    public object? FunctionResult { get; init; }
    public List<string> KernelWarnings { get; init; } = new();
    public Dictionary<string, object> SemanticMetadata { get; init; } = new();
    public bool WasFunctionChained { get; init; }
    public List<string> ChainedFunctions { get; init; } = new();
    public TimeSpan KernelProcessingTime { get; init; }
    public int KernelTokensUsed { get; init; }
}

/// <summary>
/// Semantic Kernel function definition
/// </summary>
public record SemanticKernelFunction
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string PluginName { get; init; } = string.Empty;
    public Dictionary<string, object> Parameters { get; init; } = new();
    public string ReturnType { get; init; } = string.Empty;
    public bool IsEnabled { get; init; } = true;
    public List<string> Tags { get; init; } = new();
    public Dictionary<string, object> Metadata { get; init; } = new();
}

/// <summary>
/// Semantic Kernel execution result
/// </summary>
public record SemanticKernelExecutionResult
{
    public bool Success { get; init; }
    public object? Result { get; init; }
    public string? Error { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = new();
    public List<string> Warnings { get; init; } = new();
    public TimeSpan ExecutionTime { get; init; }
    public int TokensUsed { get; init; }
    public double Cost { get; init; }
    public List<string> ExecutedFunctions { get; init; } = new();
}
