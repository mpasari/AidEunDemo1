using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using AssistantDemo.AI.Models;
using AssistantDemo.AI.Interfaces;

namespace AssistantDemo.AI.Services;

/// <summary>
/// Comprehensive AI model registry service managing all providers and models
/// </summary>
public class AIModelRegistryService : IAIModelRegistryService
{
    private readonly ILogger<AIModelRegistryService> _logger;
    private readonly AIModelConfiguration _configuration;
    private readonly Dictionary<string, AIProviderConfiguration> _providers;
    private readonly Dictionary<string, ModelPurposeMapping> _purposeMappings;

    public AIModelRegistryService(
        ILogger<AIModelRegistryService> logger,
        IOptions<AIModelConfiguration> configuration)
    {
        _logger = logger;
        _configuration = configuration.Value;
        _providers = new Dictionary<string, AIProviderConfiguration>();
        _purposeMappings = new Dictionary<string, ModelPurposeMapping>();
        
        InitializeDefaultConfiguration();
    }

    /// <summary>
    /// Initialize default AI model configuration with all major providers
    /// </summary>
    private void InitializeDefaultConfiguration()
    {
        try
        {
            // Initialize OpenAI models
            var openAIProvider = new AIProviderConfiguration
            {
                Name = "OpenAI",
                ProviderType = ProviderTypes.OpenAI,
                IsEnabled = true,
                Priority = 1,
                Models = new Dictionary<string, AIModelInfo>
                {
                    ["gpt-4o"] = new AIModelInfo
                    {
                        Name = "gpt-4o",
                        DisplayName = "GPT-4 Omni",
                        ModelType = ModelTypes.Text,
                        SupportedPurposes = new List<string> 
                        { 
                            ModelPurposes.Reasoning, 
                            ModelPurposes.Planning, 
                            ModelPurposes.Analysis,
                            ModelPurposes.CodeGeneration,
                            ModelPurposes.CreativeWriting
                        },
                        MaxTokens = 128000,
                        Temperature = 0.1,
                        TopP = 1.0,
                        MaxOutputTokens = 4096,
                        CostPer1kTokens = 0.005m,
                        CostPer1kOutputTokens = 0.015m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["multimodal"] = true,
                            ["vision"] = true,
                            ["code"] = true,
                            ["math"] = true
                        }
                    },
                    ["gpt-4o-mini"] = new AIModelInfo
                    {
                        Name = "gpt-4o-mini",
                        DisplayName = "GPT-4 Omni Mini",
                        ModelType = ModelTypes.Text,
                        SupportedPurposes = new List<string> 
                        { 
                            ModelPurposes.Reasoning, 
                            ModelPurposes.Planning, 
                            ModelPurposes.Analysis 
                        },
                        MaxTokens = 128000,
                        Temperature = 0.1,
                        TopP = 1.0,
                        MaxOutputTokens = 4096,
                        CostPer1kTokens = 0.00015m,
                        CostPer1kOutputTokens = 0.0006m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["multimodal"] = true,
                            ["code"] = true,
                            ["math"] = true
                        }
                    },
                    ["text-embedding-3-large"] = new AIModelInfo
                    {
                        Name = "text-embedding-3-large",
                        DisplayName = "Text Embedding 3 Large",
                        ModelType = ModelTypes.Embedding,
                        SupportedPurposes = new List<string> { ModelPurposes.Embedding },
                        MaxTokens = 8192,
                        CostPer1kTokens = 0.00013m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["embedding_dimension"] = 3072,
                            ["semantic_search"] = true
                        }
                    },
                    ["dall-e-3"] = new AIModelInfo
                    {
                        Name = "dall-e-3",
                        DisplayName = "DALL-E 3",
                        ModelType = ModelTypes.Image,
                        SupportedPurposes = new List<string> { ModelPurposes.ImageGeneration },
                        MaxTokens = 4000,
                        Temperature = 0.7,
                        CostPer1kTokens = 0.040m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["image_generation"] = true,
                            ["creative"] = true
                        }
                    }
                }
            };

            // Initialize Google Gemini models
            var googleProvider = new AIProviderConfiguration
            {
                Name = "Google",
                ProviderType = ProviderTypes.Google,
                IsEnabled = true,
                Priority = 2,
                Models = new Dictionary<string, AIModelInfo>
                {
                    ["gemini-1.5-pro"] = new AIModelInfo
                    {
                        Name = "gemini-1.5-pro",
                        DisplayName = "Gemini 1.5 Pro",
                        ModelType = ModelTypes.Multimodal,
                        SupportedPurposes = new List<string> 
                        { 
                            ModelPurposes.Reasoning, 
                            ModelPurposes.Planning, 
                            ModelPurposes.Analysis,
                            ModelPurposes.ImageAnalysis,
                            ModelPurposes.CodeGeneration
                        },
                        MaxTokens = 1000000,
                        Temperature = 0.1,
                        TopP = 1.0,
                        MaxOutputTokens = 8192,
                        CostPer1kTokens = 0.000375m,
                        CostPer1kOutputTokens = 0.001125m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["multimodal"] = true,
                            ["vision"] = true,
                            ["code"] = true,
                            ["math"] = true,
                            ["long_context"] = true
                        }
                    },
                    ["gemini-1.5-flash"] = new AIModelInfo
                    {
                        Name = "gemini-1.5-flash",
                        DisplayName = "Gemini 1.5 Flash",
                        ModelType = ModelTypes.Multimodal,
                        SupportedPurposes = new List<string> 
                        { 
                            ModelPurposes.Conversation, 
                            ModelPurposes.General,
                            ModelPurposes.CreativeWriting 
                        },
                        MaxTokens = 1000000,
                        Temperature = 0.1,
                        TopP = 1.0,
                        MaxOutputTokens = 8192,
                        CostPer1kTokens = 0.000075m,
                        CostPer1kOutputTokens = 0.000225m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["multimodal"] = true,
                            ["fast"] = true,
                            ["cost_effective"] = true
                        }
                    },
                    ["text-embedding-gecko-001"] = new AIModelInfo
                    {
                        Name = "text-embedding-gecko-001",
                        DisplayName = "Text Embedding Gecko",
                        ModelType = ModelTypes.Embedding,
                        SupportedPurposes = new List<string> { ModelPurposes.Embedding },
                        MaxTokens = 3072,
                        CostPer1kTokens = 0.0001m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["embedding_dimension"] = 768,
                            ["semantic_search"] = true
                        }
                    }
                }
            };

            // Initialize Anthropic Claude models
            var anthropicProvider = new AIProviderConfiguration
            {
                Name = "Anthropic",
                ProviderType = ProviderTypes.Anthropic,
                IsEnabled = true,
                Priority = 3,
                Models = new Dictionary<string, AIModelInfo>
                {
                    ["claude-3-5-sonnet"] = new AIModelInfo
                    {
                        Name = "claude-3-5-sonnet",
                        DisplayName = "Claude 3.5 Sonnet",
                        ModelType = ModelTypes.Multimodal,
                        SupportedPurposes = new List<string> 
                        { 
                            ModelPurposes.Reasoning, 
                            ModelPurposes.Planning, 
                            ModelPurposes.Analysis,
                            ModelPurposes.ImageAnalysis,
                            ModelPurposes.CodeGeneration
                        },
                        MaxTokens = 200000,
                        Temperature = 0.1,
                        TopP = 1.0,
                        MaxOutputTokens = 4096,
                        CostPer1kTokens = 0.003m,
                        CostPer1kOutputTokens = 0.015m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["multimodal"] = true,
                            ["vision"] = true,
                            ["code"] = true,
                            ["math"] = true,
                            ["safety"] = "high"
                        }
                    },
                    ["claude-3-haiku"] = new AIModelInfo
                    {
                        Name = "claude-3-haiku",
                        DisplayName = "Claude 3 Haiku",
                        ModelType = ModelTypes.Multimodal,
                        SupportedPurposes = new List<string> 
                        { 
                            ModelPurposes.Conversation, 
                            ModelPurposes.General,
                            ModelPurposes.Summarization 
                        },
                        MaxTokens = 200000,
                        Temperature = 0.1,
                        TopP = 1.0,
                        MaxOutputTokens = 4096,
                        CostPer1kTokens = 0.00025m,
                        CostPer1kOutputTokens = 0.00125m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["multimodal"] = true,
                            ["fast"] = true,
                            ["cost_effective"] = true
                        }
                    }
                }
            };

            // Initialize Meta models
            var metaProvider = new AIProviderConfiguration
            {
                Name = "Meta",
                ProviderType = ProviderTypes.Meta,
                IsEnabled = true,
                Priority = 4,
                Models = new Dictionary<string, AIModelInfo>
                {
                    ["llama-3.1-8b"] = new AIModelInfo
                    {
                        Name = "llama-3.1-8b",
                        DisplayName = "Llama 3.1 8B",
                        ModelType = ModelTypes.Text,
                        SupportedPurposes = new List<string> 
                        { 
                            ModelPurposes.Conversation, 
                            ModelPurposes.General,
                            ModelPurposes.CreativeWriting 
                        },
                        MaxTokens = 8192,
                        Temperature = 0.1,
                        TopP = 1.0,
                        MaxOutputTokens = 4096,
                        CostPer1kTokens = 0.0001m,
                        CostPer1kOutputTokens = 0.0001m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["open_source"] = true,
                            ["efficient"] = true,
                            ["local_deployment"] = true
                        }
                    },
                    ["llama-3.1-70b"] = new AIModelInfo
                    {
                        Name = "llama-3.1-70b",
                        DisplayName = "Llama 3.1 70B",
                        ModelType = ModelTypes.Text,
                        SupportedPurposes = new List<string> 
                        { 
                            ModelPurposes.Reasoning, 
                            ModelPurposes.Analysis,
                            ModelPurposes.CodeGeneration 
                        },
                        MaxTokens = 8192,
                        Temperature = 0.1,
                        TopP = 1.0,
                        MaxOutputTokens = 4096,
                        CostPer1kTokens = 0.0005m,
                        CostPer1kOutputTokens = 0.0005m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["open_source"] = true,
                            ["high_performance"] = true,
                            ["reasoning"] = true
                        }
                    }
                }
            };

            // Initialize DeepMind models (via Google)
            var deepMindProvider = new AIProviderConfiguration
            {
                Name = "DeepMind",
                ProviderType = ProviderTypes.DeepMind,
                IsEnabled = true,
                Priority = 5,
                Models = new Dictionary<string, AIModelInfo>
                {
                    ["gemini-1.5-pro-latest"] = new AIModelInfo
                    {
                        Name = "gemini-1.5-pro-latest",
                        DisplayName = "Gemini 1.5 Pro Latest",
                        ModelType = ModelTypes.Multimodal,
                        SupportedPurposes = new List<string> 
                        { 
                            ModelPurposes.Reasoning, 
                            ModelPurposes.Planning, 
                            ModelPurposes.Analysis,
                            ModelPurposes.Research,
                            ModelPurposes.CodeGeneration
                        },
                        MaxTokens = 1000000,
                        Temperature = 0.1,
                        TopP = 1.0,
                        MaxOutputTokens = 8192,
                        CostPer1kTokens = 0.000375m,
                        CostPer1kOutputTokens = 0.001125m,
                        Capabilities = new Dictionary<string, object>
                        {
                            ["multimodal"] = true,
                            ["vision"] = true,
                            ["code"] = true,
                            ["math"] = true,
                            ["research"] = true,
                            ["long_context"] = true
                        }
                    }
                }
            };

            // Add providers to registry
            _providers["OpenAI"] = openAIProvider;
            _providers["Google"] = googleProvider;
            _providers["Anthropic"] = anthropicProvider;
            _providers["Meta"] = metaProvider;
            _providers["DeepMind"] = deepMindProvider;

            // Initialize purpose mappings
            InitializePurposeMappings();

            _logger.LogInformation("AI Model Registry initialized with {ProviderCount} providers and {ModelCount} total models", 
                _providers.Count, _providers.Values.Sum(p => p.Models.Count));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing AI Model Registry");
            throw;
        }
    }

    /// <summary>
    /// Initialize purpose-based model mappings
    /// </summary>
    private void InitializePurposeMappings()
    {
        _purposeMappings[ModelPurposes.Reasoning] = new ModelPurposeMapping
        {
            Purpose = ModelPurposes.Reasoning,
            Description = "Complex reasoning and problem solving",
            PreferredModels = new List<string> { "gpt-4o", "claude-3-5-sonnet", "gemini-1.5-pro" },
            FallbackModels = new List<string> { "gpt-4o-mini", "llama-3.1-70b" },
            PurposeSpecificSettings = new Dictionary<string, object>
            {
                ["temperature"] = 0.1,
                ["max_tokens"] = 4000,
                ["enable_chain_of_thought"] = true
            }
        };

        _purposeMappings[ModelPurposes.Planning] = new ModelPurposeMapping
        {
            Purpose = ModelPurposes.Planning,
            Description = "Task planning and execution strategy",
            PreferredModels = new List<string> { "gpt-4o", "claude-3-5-sonnet", "gemini-1.5-pro" },
            FallbackModels = new List<string> { "gpt-4o-mini", "llama-3.1-70b" },
            PurposeSpecificSettings = new Dictionary<string, object>
            {
                ["temperature"] = 0.1,
                ["max_tokens"] = 4000,
                ["enable_structured_output"] = true
            }
        };

        _purposeMappings[ModelPurposes.Embedding] = new ModelPurposeMapping
        {
            Purpose = ModelPurposes.Embedding,
            Description = "Text embedding for semantic search",
            PreferredModels = new List<string> { "text-embedding-3-large", "text-embedding-gecko-001" },
            FallbackModels = new List<string> { "text-embedding-3-small" },
            PurposeSpecificSettings = new Dictionary<string, object>
            {
                ["normalize_embeddings"] = true,
                ["truncate"] = "END"
            }
        };

        _purposeMappings[ModelPurposes.ImageGeneration] = new ModelPurposeMapping
        {
            Purpose = ModelPurposes.ImageGeneration,
            Description = "Image generation from text descriptions",
            PreferredModels = new List<string> { "dall-e-3" },
            FallbackModels = new List<string> { "dall-e-2" },
            PurposeSpecificSettings = new Dictionary<string, object>
            {
                ["quality"] = "standard",
                ["style"] = "vivid",
                ["size"] = "1024x1024"
            }
        };

        _purposeMappings[ModelPurposes.ImageAnalysis] = new ModelPurposeMapping
        {
            Purpose = ModelPurposes.ImageAnalysis,
            Description = "Image understanding and analysis",
            PreferredModels = new List<string> { "gpt-4o", "claude-3-5-sonnet", "gemini-1.5-pro" },
            FallbackModels = new List<string> { "gpt-4o-mini" },
            PurposeSpecificSettings = new Dictionary<string, object>
            {
                ["temperature"] = 0.1,
                ["max_tokens"] = 2000,
                ["enable_detailed_analysis"] = true
            }
        };

        _purposeMappings[ModelPurposes.CodeGeneration] = new ModelPurposeMapping
        {
            Purpose = ModelPurposes.CodeGeneration,
            Description = "Code generation and programming assistance",
            PreferredModels = new List<string> { "gpt-4o", "claude-3-5-sonnet", "gemini-1.5-pro" },
            FallbackModels = new List<string> { "gpt-4o-mini", "llama-3.1-70b" },
            PurposeSpecificSettings = new Dictionary<string, object>
            {
                ["temperature"] = 0.1,
                ["max_tokens"] = 4000,
                ["enable_code_explanation"] = true
            }
        };

        _purposeMappings[ModelPurposes.Summarization] = new ModelPurposeMapping
        {
            Purpose = ModelPurposes.Summarization,
            Description = "Text summarization and compression",
            PreferredModels = new List<string> { "gpt-4o-mini", "claude-3-haiku", "gemini-1.5-flash" },
            FallbackModels = new List<string> { "gpt-4o", "llama-3.1-8b" },
            PurposeSpecificSettings = new Dictionary<string, object>
            {
                ["temperature"] = 0.3,
                ["max_tokens"] = 1000,
                ["enable_bullet_points"] = true
            }
        };

        _purposeMappings[ModelPurposes.Conversation] = new ModelPurposeMapping
        {
            Purpose = ModelPurposes.Conversation,
            Description = "General conversation and chat",
            PreferredModels = new List<string> { "gpt-4o-mini", "claude-3-haiku", "gemini-1.5-flash" },
            FallbackModels = new List<string> { "llama-3.1-8b", "gpt-4o" },
            PurposeSpecificSettings = new Dictionary<string, object>
            {
                ["temperature"] = 0.7,
                ["max_tokens"] = 2000,
                ["enable_personality"] = true
            }
        };
    }

    public async Task<AIModelInfo?> GetBestModelForPurposeAsync(string purpose, string? preferredProvider = null)
    {
        try
        {
            if (!_purposeMappings.TryGetValue(purpose, out var mapping))
            {
                _logger.LogWarning("No purpose mapping found for: {Purpose}", purpose);
                return null;
            }

            // Try preferred models first
            foreach (var modelName in mapping.PreferredModels)
            {
                var model = await GetModelByNameAsync(modelName);
                if (model?.IsAvailable == true)
                {
                    return model;
                }
            }

            // Try fallback models
            foreach (var modelName in mapping.FallbackModels)
            {
                var model = await GetModelByNameAsync(modelName);
                if (model?.IsAvailable == true)
                {
                    return model;
                }
            }

            _logger.LogWarning("No available models found for purpose: {Purpose}", purpose);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting best model for purpose: {Purpose}", purpose);
            return null;
        }
    }

    public async Task<AIModelInfo?> GetModelByNameAsync(string modelName)
    {
        try
        {
            foreach (var provider in _providers.Values)
            {
                if (provider.Models.TryGetValue(modelName, out var model))
                {
                    return model;
                }
            }

            _logger.LogWarning("Model not found: {ModelName}", modelName);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting model by name: {ModelName}", modelName);
            return null;
        }
    }

    public async Task<List<AIModelInfo>> GetModelsByProviderAsync(string providerName)
    {
        try
        {
            if (_providers.TryGetValue(providerName, out var provider))
            {
                return provider.Models.Values.Where(m => m.IsAvailable).ToList();
            }

            return new List<AIModelInfo>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting models by provider: {ProviderName}", providerName);
            return new List<AIModelInfo>();
        }
    }

    public async Task<List<AIModelInfo>> GetModelsByPurposeAsync(string purpose)
    {
        try
        {
            var models = new List<AIModelInfo>();
            
            foreach (var provider in _providers.Values)
            {
                foreach (var model in provider.Models.Values)
                {
                    if (model.IsAvailable && model.SupportedPurposes.Contains(purpose))
                    {
                        models.Add(model);
                    }
                }
            }

            return models.OrderBy(m => m.CostPer1kTokens).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting models by purpose: {Purpose}", purpose);
            return new List<AIModelInfo>();
        }
    }

    public async Task<List<string>> GetAvailablePurposesAsync()
    {
        return _purposeMappings.Keys.ToList();
    }

    public async Task<List<string>> GetAvailableProvidersAsync()
    {
        return _providers.Values
            .Where(p => p.IsEnabled)
            .OrderBy(p => p.Priority)
            .Select(p => p.Name)
            .ToList();
    }

    public async Task<bool> IsModelAvailableAsync(string modelName)
    {
        var model = await GetModelByNameAsync(modelName);
        return model?.IsAvailable == true;
    }

    public async Task<decimal> GetModelCostAsync(string modelName, int inputTokens, int outputTokens = 0)
    {
        try
        {
            var model = await GetModelByNameAsync(modelName);
            if (model == null) return 0;

            var inputCost = (inputTokens / 1000.0m) * model.CostPer1kTokens;
            var outputCost = (outputTokens / 1000.0m) * model.CostPer1kOutputTokens;
            
            return inputCost + outputCost;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating model cost for: {ModelName}", modelName);
            return 0;
        }
    }

    public async Task<Dictionary<string, object>> GetModelCapabilitiesAsync(string modelName)
    {
        try
        {
            var model = await GetModelByNameAsync(modelName);
            return model?.Capabilities ?? new Dictionary<string, object>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting model capabilities for: {ModelName}", modelName);
            return new Dictionary<string, object>();
        }
    }
}
