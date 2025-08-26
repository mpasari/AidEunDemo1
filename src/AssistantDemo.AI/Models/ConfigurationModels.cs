using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.AI.Models;

/// <summary>
/// Configuration for Semantic Kernel orchestration
/// </summary>
public class SemanticKernelOptions
{
    public const string SectionName = "SemanticKernel";
    
    public string DefaultProvider { get; set; } = "OpenAI";
    public string DefaultModel { get; set; } = "gpt-4";
    public TimeSpan DefaultTimeout { get; set; } = TimeSpan.FromMinutes(5);
    public int MaxTokens { get; set; } = 4000;
    public double Temperature { get; set; } = 0.1;
    public bool EnableMemory { get; set; } = true;
    public bool EnableCaching { get; set; } = true;
    public int MaxFunctionChainLength { get; set; } = 10;
    
    public Dictionary<string, ProviderOptions> Providers { get; set; } = new();
}

/// <summary>
/// Configuration for a specific AI provider
/// </summary>
public class ProviderOptions
{
    public string? ApiKey { get; set; }
    public string? Endpoint { get; set; }
    public string? Organization { get; set; }
    public string ModelName { get; set; } = "gpt-4";
    public int MaxTokens { get; set; } = 4000;
    public double Temperature { get; set; } = 0.1;
    public Dictionary<string, object> AdditionalSettings { get; set; } = new();
}

/// <summary>
/// Configuration for caching
/// </summary>
public class CachingOptions
{
    public const string SectionName = "Caching";
    
    public TimeSpan DefaultExpiration { get; set; } = TimeSpan.FromMinutes(30);
    public int MaxSize { get; set; } = 1000;
    public RedisOptions Redis { get; set; } = new();
}

/// <summary>
/// Configuration for Redis caching
/// </summary>
public class RedisOptions
{
    public string ConnectionString { get; set; } = "localhost:6379";
    public string InstanceName { get; set; } = "AssistantDemo:";
    public int DefaultDatabase { get; set; } = 0;
}

/// <summary>
/// Configuration for orchestration
/// </summary>
public class OrchestrationOptions
{
    public const string SectionName = "Orchestration";
    
    public string DefaultStrategy { get; set; } = "Adaptive";
    public bool EnableParallelExecution { get; set; } = true;
    public bool EnableConditionalLogic { get; set; } = true;
    public bool EnableHumanInput { get; set; } = true;
    public int MaxParallelSteps { get; set; } = 5;
    public TimeSpan DefaultTimeout { get; set; } = TimeSpan.FromMinutes(5);
    public RetryPolicyOptions RetryPolicy { get; set; } = new();
}

/// <summary>
/// Configuration for retry policies
/// </summary>
public class RetryPolicyOptions
{
    public int MaxRetries { get; set; } = 3;
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(5);
}

/// <summary>
/// Configuration for performance monitoring
/// </summary>
public class PerformanceOptions
{
    public const string SectionName = "Performance";
    
    public bool EnableMetrics { get; set; } = true;
    public bool EnableTokenTracking { get; set; } = true;
    public bool EnableCostTracking { get; set; } = true;
    public int MetricsRetentionDays { get; set; } = 30;
}

/// <summary>
/// Configuration for conversation management
/// </summary>
public class ConversationOptions
{
    public const string SectionName = "Conversation";
    
    public int MaxMessagesPerContext { get; set; } = 50;
    public int MaxTokensPerSummary { get; set; } = 1000;
    public TimeSpan ContextExpiration { get; set; } = TimeSpan.FromHours(24);
    public bool EnableAutoSummarization { get; set; } = true;
    public bool EnableContextCompression { get; set; } = true;
}

/// <summary>
/// Configuration for tool management
/// </summary>
public class ToolManagementOptions
{
    public const string SectionName = "ToolManagement";
    
    public bool EnableAutoDiscovery { get; set; } = true;
    public bool EnableToolValidation { get; set; } = true;
    public bool EnableToolCaching { get; set; } = true;
    public int MaxToolCacheSize { get; set; } = 1000;
    public TimeSpan ToolCacheExpiration { get; set; } = TimeSpan.FromHours(1);
}

/// <summary>
/// Configuration for learning and adaptation
/// </summary>
public class LearningOptions
{
    public const string SectionName = "Learning";
    
    public bool EnableExecutionLearning { get; set; } = true;
    public bool EnableStrategyAdaptation { get; set; } = true;
    public bool EnablePerformanceOptimization { get; set; } = true;
    public int LearningDataRetentionDays { get; set; } = 90;
    public double MinimumConfidenceThreshold { get; set; } = 0.7;
}
