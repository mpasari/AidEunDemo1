using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.AI.Models;

/// <summary>
/// Comprehensive AI model configuration supporting all major providers
/// </summary>
public class AIModelConfiguration
{
    public const string SectionName = "AIModels";
    
    public string DefaultProvider { get; set; } = "OpenAI";
    public string DefaultModel { get; set; } = "gpt-4";
    public bool EnableFallback { get; set; } = true;
    public int MaxRetries { get; set; } = 3;
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);
    
    public Dictionary<string, AIProviderConfiguration> Providers { get; set; } = new();
    public Dictionary<string, ModelPurposeMapping> PurposeMappings { get; set; } = new();
}

/// <summary>
/// Configuration for a specific AI provider
/// </summary>
public class AIProviderConfiguration
{
    public string Name { get; set; } = string.Empty;
    public string ProviderType { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public int Priority { get; set; } = 1; // Lower number = higher priority
    
    // API Configuration
    public string? ApiKey { get; set; }
    public string? Endpoint { get; set; }
    public string? Organization { get; set; }
    public string? ProjectId { get; set; } // For Google/Gemini
    
    // Rate Limiting
    public int RequestsPerMinute { get; set; } = 60;
    public int TokensPerMinute { get; set; } = 100000;
    
    // Models available for this provider
    public Dictionary<string, AIModelInfo> Models { get; set; } = new();
    
    // Additional settings
    public Dictionary<string, object> AdditionalSettings { get; set; } = new();
}

/// <summary>
/// Information about a specific AI model
/// </summary>
public class AIModelInfo
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string ModelType { get; set; } = string.Empty; // text, image, multimodal, embedding
    public List<string> SupportedPurposes { get; set; } = new();
    public int MaxTokens { get; set; } = 4000;
    public double Temperature { get; set; } = 0.1;
    public double TopP { get; set; } = 1.0;
    public int MaxOutputTokens { get; set; } = 1000;
    public bool IsAvailable { get; set; } = true;
    public decimal CostPer1kTokens { get; set; } = 0.01m;
    public decimal CostPer1kOutputTokens { get; set; } = 0.03m;
    public Dictionary<string, object> Capabilities { get; set; } = new();
}

/// <summary>
/// Mapping of model purposes to specific models
/// </summary>
public class ModelPurposeMapping
{
    public string Purpose { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> PreferredModels { get; set; } = new();
    public List<string> FallbackModels { get; set; } = new();
    public Dictionary<string, object> PurposeSpecificSettings { get; set; } = new();
}

/// <summary>
/// Model purpose constants
/// </summary>
public static class ModelPurposes
{
    public const string Reasoning = "reasoning";
    public const string Planning = "planning";
    public const string Summarization = "summarization";
    public const string Embedding = "embedding";
    public const string ImageGeneration = "image_generation";
    public const string ImageAnalysis = "image_analysis";
    public const string CodeGeneration = "code_generation";
    public const string Translation = "translation";
    public const string CreativeWriting = "creative_writing";
    public const string Analysis = "analysis";
    public const string Conversation = "conversation";
    public const string Classification = "classification";
    public const string Extraction = "extraction";
    public const string Generation = "generation";
}

/// <summary>
/// Provider type constants
/// </summary>
public static class ProviderTypes
{
    public const string OpenAI = "OpenAI";
    public const string AzureOpenAI = "AzureOpenAI";
    public const string Google = "Google";
    public const string Anthropic = "Anthropic";
    public const string DeepMind = "DeepMind";
    public const string Meta = "Meta";
    public const string Cohere = "Cohere";
    public const string HuggingFace = "HuggingFace";
    public const string Local = "Local";
}

/// <summary>
/// Model type constants
/// </summary>
public static class ModelTypes
{
    public const string Text = "text";
    public const string Image = "image";
    public const string Multimodal = "multimodal";
    public const string Embedding = "embedding";
    public const string Code = "code";
    public const string Audio = "audio";
}
