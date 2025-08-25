using AssistantDemo.AI.Interfaces;
using AssistantDemo.Core.Entities;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace AssistantDemo.AI.Services;

public class IntentService : IIntentService
{
    private readonly ILogger<IntentService> _logger;
    private readonly Dictionary<string, List<IntentExample>> _intentExamples;
    private readonly Dictionary<string, List<string>> _intentPatterns;

    public IntentService(ILogger<IntentService> logger)
    {
        _logger = logger;
        _intentExamples = InitializeIntentExamples();
        _intentPatterns = InitializeIntentPatterns();
    }

    public async Task<IntentResult> ClassifyIntentAsync(string userInput, string tenantCode, Guid userId)
    {
        try
        {
            _logger.LogInformation("Classifying intent for input: {UserInput}", userInput);

            // First try pattern-based classification for speed
            var patternResult = ClassifyByPatterns(userInput);
            if (patternResult.Confidence > 0.8)
            {
                _logger.LogInformation("Pattern-based classification successful with confidence: {Confidence}", patternResult.Confidence);
                return patternResult;
            }

            // Fall back to rule-based classification
            var ruleResult = ClassifyByRules(userInput);
            if (ruleResult.Confidence > 0.6)
            {
                _logger.LogInformation("Rule-based classification successful with confidence: {Confidence}", ruleResult.Confidence);
                return ruleResult;
            }

            // Default to mixed intent if confidence is low
            var defaultResult = new IntentResult
            {
                IntentType = "mixed",
                Confidence = 0.5,
                Parameters = new Dictionary<string, object>(),
                SuggestedTools = new List<string> { "web_search", "document_analysis", "general_tools" },
                Reasoning = "Low confidence classification, defaulting to mixed intent",
                RequiresHumanInput = false,
                EstimatedExecutionTime = TimeSpan.FromSeconds(30)
            };

            _logger.LogInformation("Default classification used with confidence: {Confidence}", defaultResult.Confidence);
            return defaultResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during intent classification");
            return new IntentResult
            {
                IntentType = "error",
                Confidence = 0.0,
                Reasoning = "Error during intent classification",
                RequiresHumanInput = true,
                EstimatedExecutionTime = TimeSpan.Zero
            };
        }
    }

    public async Task<bool> CacheIntentAsync(string userInput, IntentResult intent, string tenantCode)
    {
        // TODO: Implement Redis caching
        await Task.Delay(1); // Simulate async operation
        _logger.LogInformation("Intent cached for input: {UserInput}", userInput);
        return true;
    }

    public async Task<IntentResult?> GetCachedIntentAsync(string userInput, string tenantCode)
    {
        // TODO: Implement Redis caching retrieval
        await Task.Delay(1); // Simulate async operation
        return null;
    }

    public async Task<List<IntentExample>> GetIntentExamplesAsync(string intentType)
    {
        await Task.Delay(1); // Simulate async operation
        return _intentExamples.GetValueOrDefault(intentType, new List<IntentExample>());
    }

    public async Task<bool> TrainIntentModelAsync(List<IntentTrainingData> trainingData)
    {
        // TODO: Implement model training
        await Task.Delay(1); // Simulate async operation
        _logger.LogInformation("Training intent model with {Count} examples", trainingData.Count);
        return true;
    }

    private IntentResult ClassifyByPatterns(string userInput)
    {
        var input = userInput.ToLowerInvariant();
        var maxConfidence = 0.0;
        var bestIntent = "mixed";

        foreach (var pattern in _intentPatterns)
        {
            var intentType = pattern.Key;
            var patterns = pattern.Value;

            foreach (var patternStr in patterns)
            {
                if (Regex.IsMatch(input, patternStr, RegexOptions.IgnoreCase))
                {
                    var confidence = CalculatePatternConfidence(input, patternStr);
                    if (confidence > maxConfidence)
                    {
                        maxConfidence = confidence;
                        bestIntent = intentType;
                    }
                }
            }
        }

        return CreateIntentResult(bestIntent, maxConfidence, userInput);
    }

    private IntentResult ClassifyByRules(string userInput)
    {
        var input = userInput.ToLowerInvariant();
        var confidence = 0.0;
        var intentType = "mixed";

        // Web search patterns
        if (ContainsWebSearchKeywords(input))
        {
            intentType = "web_search";
            confidence = 0.7;
        }
        // Document analysis patterns
        else if (ContainsDocumentAnalysisKeywords(input))
        {
            intentType = "document_analysis";
            confidence = 0.7;
        }
        // Tool calling patterns
        else if (ContainsToolCallingKeywords(input))
        {
            intentType = "tool_calling";
            confidence = 0.7;
        }
        // Mixed intent
        else
        {
            intentType = "mixed";
            confidence = 0.5;
        }

        return CreateIntentResult(intentType, confidence, userInput);
    }

    private bool ContainsWebSearchKeywords(string input)
    {
        var keywords = new[] { "search", "find", "look up", "what is", "how to", "latest", "news", "weather" };
        return keywords.Any(keyword => input.Contains(keyword));
    }

    private bool ContainsDocumentAnalysisKeywords(string input)
    {
        var keywords = new[] { "analyze", "summarize", "extract", "document", "pdf", "word", "excel", "content" };
        return keywords.Any(keyword => input.Contains(keyword));
    }

    private bool ContainsToolCallingKeywords(string input)
    {
        var keywords = new[] { "send email", "create", "update", "delete", "calculate", "convert", "schedule" };
        return keywords.Any(keyword => input.Contains(keyword));
    }

    private double CalculatePatternConfidence(string input, string pattern)
    {
        // Simple confidence calculation based on pattern match
        var match = Regex.Match(input, pattern, RegexOptions.IgnoreCase);
        if (match.Success)
        {
            var matchLength = match.Length;
            var inputLength = input.Length;
            return Math.Min(1.0, (double)matchLength / inputLength * 0.8 + 0.2);
        }
        return 0.0;
    }

    private IntentResult CreateIntentResult(string intentType, double confidence, string userInput)
    {
        var parameters = new Dictionary<string, object>();
        var suggestedTools = new List<string>();
        var reasoning = "";
        var requiresHumanInput = false;
        var estimatedTime = TimeSpan.Zero;

        switch (intentType)
        {
            case "web_search":
                parameters["query"] = userInput;
                suggestedTools.AddRange(new[] { "web_search", "news_search", "weather_api" });
                reasoning = "User input contains search-related keywords";
                estimatedTime = TimeSpan.FromSeconds(15);
                break;

            case "document_analysis":
                parameters["content"] = userInput;
                suggestedTools.AddRange(new[] { "document_processor", "text_analyzer", "summarizer" });
                reasoning = "User input contains document analysis keywords";
                estimatedTime = TimeSpan.FromSeconds(45);
                break;

            case "tool_calling":
                parameters["action"] = ExtractActionFromInput(userInput);
                suggestedTools.AddRange(new[] { "email_sender", "calendar", "calculator" });
                reasoning = "User input contains action-oriented keywords";
                estimatedTime = TimeSpan.FromSeconds(30);
                break;

            default: // mixed
                parameters["input"] = userInput;
                suggestedTools.AddRange(new[] { "web_search", "document_processor", "general_tools" });
                reasoning = "Mixed intent detected, will use multiple tools";
                estimatedTime = TimeSpan.FromSeconds(60);
                break;
        }

        return new IntentResult
        {
            IntentType = intentType,
            Confidence = confidence,
            Parameters = parameters,
            SuggestedTools = suggestedTools,
            Reasoning = reasoning,
            RequiresHumanInput = requiresHumanInput,
            EstimatedExecutionTime = estimatedTime
        };
    }

    private string ExtractActionFromInput(string input)
    {
        // Simple action extraction
        var actions = new[] { "send", "create", "update", "delete", "calculate", "convert", "schedule" };
        var action = actions.FirstOrDefault(a => input.ToLowerInvariant().Contains(a));
        return action ?? "unknown";
    }

    private Dictionary<string, List<IntentExample>> InitializeIntentExamples()
    {
        return new Dictionary<string, List<IntentExample>>
        {
            ["web_search"] = new List<IntentExample>
            {
                new() { IntentType = "web_search", Example = "What is the weather like today?", Description = "Weather information request" },
                new() { IntentType = "web_search", Example = "Search for latest AI news", Description = "News search request" },
                new() { IntentType = "web_search", Example = "How to cook pasta?", Description = "How-to search request" }
            },
            ["document_analysis"] = new List<IntentExample>
            {
                new() { IntentType = "document_analysis", Example = "Summarize this document", Description = "Document summarization" },
                new() { IntentType = "document_analysis", Example = "Extract key points from PDF", Description = "Content extraction" },
                new() { IntentType = "document_analysis", Example = "Analyze this text", Description = "Text analysis" }
            },
            ["tool_calling"] = new List<IntentExample>
            {
                new() { IntentType = "tool_calling", Example = "Send email to john@example.com", Description = "Email sending" },
                new() { IntentType = "tool_calling", Example = "Schedule meeting for tomorrow", Description = "Calendar scheduling" },
                new() { IntentType = "tool_calling", Example = "Calculate 15% of 200", Description = "Calculation" }
            }
        };
    }

    private Dictionary<string, List<string>> InitializeIntentPatterns()
    {
        return new Dictionary<string, List<string>>
        {
            ["web_search"] = new List<string>
            {
                @"\b(what|how|when|where|why|who)\s+(is|are|was|were|do|does|did|can|could|should|would)\b",
                @"\b(search|find|look up|look for)\b",
                @"\b(latest|recent|current|today|now)\b",
                @"\b(weather|news|information|details)\b"
            },
            ["document_analysis"] = new List<string>
            {
                @"\b(analyze|analyzing|analysis)\b",
                @"\b(summarize|summary|summarizing)\b",
                @"\b(extract|extracting|extraction)\b",
                @"\b(document|pdf|word|excel|content|text)\b"
            },
            ["tool_calling"] = new List<string>
            {
                @"\b(send|sending|sent)\s+(email|message|notification)\b",
                @"\b(create|creating|created|make|making|made)\b",
                @"\b(update|updating|updated|modify|modifying|modified)\b",
                @"\b(delete|deleting|deleted|remove|removing|removed)\b",
                @"\b(calculate|calculating|calculated|compute|computing|computed)\b",
                @"\b(schedule|scheduling|scheduled|book|booking|booked)\b"
            }
        };
    }
}
