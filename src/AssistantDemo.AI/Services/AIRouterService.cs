using AssistantDemo.AI.Interfaces;
using AssistantDemo.Core.Entities;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.AI.Services;

public class AIRouterService : IAIRouterService
{
    private readonly ILogger<AIRouterService> _logger;
    private readonly Dictionary<string, List<LLMProvider>> _availableProviders;
    private readonly Dictionary<string, LLMContextHint> _contextHints;

    public AIRouterService(ILogger<AIRouterService> logger)
    {
        _logger = logger;
        _availableProviders = InitializeProviders();
        _contextHints = InitializeContextHints();
    }

    public async Task<LLMSelection> SelectLLMAsync(string useCase, string tenantCode, Dictionary<string, object> context)
    {
        try
        {
            _logger.LogInformation("Selecting LLM for use case: {UseCase} in tenant: {TenantCode}", useCase, tenantCode);

            var availableProviders = await GetAvailableProvidersAsync(tenantCode);
            var contextHint = await GetContextHintAsync(useCase, tenantCode);

            var selection = SelectBestProvider(useCase, availableProviders, context, contextHint);

            _logger.LogInformation("Selected LLM: {ProviderId} for use case: {UseCase}", selection.ProviderId, useCase);
            return selection;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error selecting LLM for use case: {UseCase}", useCase);
            return CreateDefaultSelection(useCase);
        }
    }

    public async Task<List<LLMProvider>> GetAvailableProvidersAsync(string tenantCode)
    {
        await Task.Delay(1); // Simulate async operation
        
        // Filter providers based on tenant capabilities
        var providers = _availableProviders.GetValueOrDefault(tenantCode, new List<LLMProvider>());
        if (!providers.Any())
        {
            // Fall back to default providers
            providers = _availableProviders.GetValueOrDefault("default", new List<LLMProvider>());
        }

        return providers.Where(p => p.IsAvailable).ToList();
    }

    public async Task<bool> UpdateProviderStatusAsync(string providerId, bool isAvailable)
    {
        await Task.Delay(1); // Simulate async operation
        
        foreach (var tenantProviders in _availableProviders.Values)
        {
            var provider = tenantProviders.FirstOrDefault(p => p.Id == providerId);
            if (provider != null)
            {
                // In a real implementation, this would update the database
                _logger.LogInformation("Updated provider {ProviderId} status to: {IsAvailable}", providerId, isAvailable);
                return true;
            }
        }

        return false;
    }

    public async Task<LLMContextHint> GetContextHintAsync(string useCase, string tenantCode)
    {
        await Task.Delay(1); // Simulate async operation
        
        var key = $"{tenantCode}_{useCase}";
        var hint = _contextHints.GetValueOrDefault(key, _contextHints.GetValueOrDefault("default", new LLMContextHint()));
        
        return hint;
    }

    public async Task<bool> UpdateContextHintAsync(LLMContextHint hint)
    {
        await Task.Delay(1); // Simulate async operation
        
        var key = $"{hint.TenantCode}_{hint.UseCase}";
        _contextHints[key] = hint with { LastUpdated = DateTime.UtcNow };
        
        _logger.LogInformation("Updated context hint for use case: {UseCase} in tenant: {TenantCode}", hint.UseCase, hint.TenantCode);
        return true;
    }

    private LLMSelection SelectBestProvider(string useCase, List<LLMProvider> providers, Dictionary<string, object> context, LLMContextHint contextHint)
    {
        if (!providers.Any())
        {
            return CreateDefaultSelection(useCase);
        }

        var scoredProviders = providers.Select(p => new
        {
            Provider = p,
            Score = CalculateProviderScore(p, useCase, context, contextHint)
        }).OrderByDescending(x => x.Score).ToList();

        var bestProvider = scoredProviders.First();
        var selection = new LLMSelection
        {
            ProviderId = bestProvider.Provider.Id,
            ModelName = bestProvider.Provider.Name,
            Reason = $"Selected based on score: {bestProvider.Score:F2}",
            Confidence = Math.Min(1.0, bestProvider.Score / 100.0),
            Configuration = GetProviderConfiguration(bestProvider.Provider, useCase),
            ContextHint = contextHint
        };

        return selection;
    }

    private double CalculateProviderScore(LLMProvider provider, string useCase, Dictionary<string, object> context, LLMContextHint contextHint)
    {
        var score = 0.0;

        // Base score for supported use cases
        if (provider.SupportedUseCases.Contains(useCase))
        {
            score += 30.0;
        }

        // Cost efficiency score (lower cost = higher score)
        var costScore = Math.Max(0, 20.0 - (provider.CostPerToken * 1000));
        score += costScore;

        // Performance score (faster response = higher score)
        var performanceScore = Math.Max(0, 20.0 - (provider.AverageResponseTime.TotalSeconds * 2));
        score += performanceScore;

        // Capability score
        var capabilityScore = CalculateCapabilityScore(provider.Capabilities, useCase);
        score += capabilityScore;

        // Context hint effectiveness
        if (contextHint.EffectivenessScore > 0)
        {
            score += contextHint.EffectivenessScore * 10.0;
        }

        // Availability bonus
        if (provider.IsAvailable)
        {
            score += 10.0;
        }

        return Math.Max(0, score);
    }

    private double CalculateCapabilityScore(Dictionary<string, object> capabilities, string useCase)
    {
        var score = 0.0;

        switch (useCase)
        {
            case "intent_classification":
                if (capabilities.ContainsKey("nlp") && capabilities.ContainsKey("classification"))
                    score += 15.0;
                break;

            case "plan_generation":
                if (capabilities.ContainsKey("reasoning") && capabilities.ContainsKey("planning"))
                    score += 15.0;
                break;

            case "execution":
                if (capabilities.ContainsKey("execution") && capabilities.ContainsKey("monitoring"))
                    score += 15.0;
                break;

            case "reasoning":
                if (capabilities.ContainsKey("reasoning") && capabilities.ContainsKey("logic"))
                    score += 15.0;
                break;

            default:
                score += 10.0; // General capability
                break;
        }

        return score;
    }

    private Dictionary<string, object> GetProviderConfiguration(LLMProvider provider, string useCase)
    {
        var config = new Dictionary<string, object>
        {
            ["temperature"] = GetTemperatureForUseCase(useCase),
            ["max_tokens"] = GetMaxTokensForUseCase(useCase),
            ["model"] = provider.Name,
            ["provider"] = provider.Type
        };

        // Add use case specific configurations
        switch (useCase)
        {
            case "intent_classification":
                config["system_prompt"] = "You are an intent classification system. Analyze the user input and classify it into one of the predefined intent types.";
                break;

            case "plan_generation":
                config["system_prompt"] = "You are a plan generation system. Create detailed execution plans based on user requirements.";
                break;

            case "execution":
                config["system_prompt"] = "You are an execution engine. Execute plans step by step with proper error handling.";
                break;

            case "reasoning":
                config["system_prompt"] = "You are a reasoning system. Provide logical analysis and problem-solving capabilities.";
                break;
        }

        return config;
    }

    private double GetTemperatureForUseCase(string useCase)
    {
        return useCase switch
        {
            "intent_classification" => 0.1,  // Low temperature for consistent classification
            "plan_generation" => 0.3,         // Medium temperature for creative planning
            "execution" => 0.0,               // Zero temperature for deterministic execution
            "reasoning" => 0.2,               // Low temperature for logical reasoning
            _ => 0.3                          // Default temperature
        };
    }

    private int GetMaxTokensForUseCase(string useCase)
    {
        return useCase switch
        {
            "intent_classification" => 100,   // Short responses for classification
            "plan_generation" => 1000,        // Medium responses for planning
            "execution" => 500,               // Medium responses for execution
            "reasoning" => 800,               // Medium responses for reasoning
            _ => 500                          // Default token limit
        };
    }

    private LLMSelection CreateDefaultSelection(string useCase)
    {
        return new LLMSelection
        {
            ProviderId = "default",
            ModelName = "gpt-4",
            Reason = "Default selection due to no available providers",
            Confidence = 0.5,
            Configuration = new Dictionary<string, object>
            {
                ["temperature"] = 0.3,
                ["max_tokens"] = 500,
                ["model"] = "gpt-4",
                ["provider"] = "openai"
            },
            ContextHint = new LLMContextHint
            {
                UseCase = useCase,
                SystemPrompt = "You are a general-purpose AI assistant.",
                Examples = new List<string>(),
                Parameters = new Dictionary<string, object>(),
                TenantCode = "default",
                LastUpdated = DateTime.UtcNow,
                EffectivenessScore = 0.5
            }
        };
    }

    private Dictionary<string, List<LLMProvider>> InitializeProviders()
    {
        return new Dictionary<string, List<LLMProvider>>
        {
            ["default"] = new List<LLMProvider>
            {
                new LLMProvider
                {
                    Id = "openai-gpt4",
                    Name = "GPT-4",
                    Type = "OpenAI",
                    IsAvailable = true,
                    SupportedUseCases = new List<string> { "intent_classification", "plan_generation", "reasoning", "execution" },
                    Capabilities = new Dictionary<string, object>
                    {
                        ["nlp"] = true,
                        ["classification"] = true,
                        ["reasoning"] = true,
                        ["planning"] = true,
                        ["execution"] = true,
                        ["monitoring"] = true,
                        ["logic"] = true
                    },
                    CostPerToken = 0.03,
                    AverageResponseTime = TimeSpan.FromSeconds(2)
                },
                new LLMProvider
                {
                    Id = "anthropic-claude",
                    Name = "Claude-3",
                    Type = "Anthropic",
                    IsAvailable = true,
                    SupportedUseCases = new List<string> { "intent_classification", "plan_generation", "reasoning" },
                    Capabilities = new Dictionary<string, object>
                    {
                        ["nlp"] = true,
                        ["classification"] = true,
                        ["reasoning"] = true,
                        ["planning"] = true,
                        ["logic"] = true
                    },
                    CostPerToken = 0.025,
                    AverageResponseTime = TimeSpan.FromSeconds(3)
                },
                new LLMProvider
                {
                    Id = "azure-gpt4",
                    Name = "Azure GPT-4",
                    Type = "Azure",
                    IsAvailable = true,
                    SupportedUseCases = new List<string> { "intent_classification", "plan_generation", "execution" },
                    Capabilities = new Dictionary<string, object>
                    {
                        ["nlp"] = true,
                        ["classification"] = true,
                        ["planning"] = true,
                        ["execution"] = true,
                        ["monitoring"] = true
                    },
                    CostPerToken = 0.03,
                    AverageResponseTime = TimeSpan.FromSeconds(2.5)
                }
            }
        };
    }

    private Dictionary<string, LLMContextHint> InitializeContextHints()
    {
        return new Dictionary<string, LLMContextHint>
        {
            ["default_intent_classification"] = new LLMContextHint
            {
                UseCase = "intent_classification",
                SystemPrompt = "You are an intent classification system. Analyze user input and classify it into: web_search, document_analysis, tool_calling, or mixed. Provide confidence score and reasoning.",
                Examples = new List<string>
                {
                    "User: 'What is the weather like?' → Intent: web_search, Confidence: 0.95",
                    "User: 'Summarize this document' → Intent: document_analysis, Confidence: 0.90",
                    "User: 'Send email to john@example.com' → Intent: tool_calling, Confidence: 0.85"
                },
                Parameters = new Dictionary<string, object>
                {
                    ["max_confidence_threshold"] = 0.8,
                    ["fallback_intent"] = "mixed"
                },
                TenantCode = "default",
                LastUpdated = DateTime.UtcNow,
                EffectivenessScore = 0.85
            },
            ["default_plan_generation"] = new LLMContextHint
            {
                UseCase = "plan_generation",
                SystemPrompt = "You are a plan generation system. Create detailed execution plans with steps, estimated times, and tool requirements.",
                Examples = new List<string>
                {
                    "Input: 'Search for AI news' → Plan: [1] Analyze query (2s), [2] Execute search (10s), [3] Format results (3s)",
                    "Input: 'Analyze PDF document' → Plan: [1] Extract content (15s), [2] Analyze content (25s), [3] Generate summary (10s)"
                },
                Parameters = new Dictionary<string, object>
                {
                    ["max_steps"] = 10,
                    ["time_estimation"] = true,
                    ["cost_estimation"] = true
                },
                TenantCode = "default",
                LastUpdated = DateTime.UtcNow,
                EffectivenessScore = 0.80
            }
        };
    }
}
