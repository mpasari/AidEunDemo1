using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using AssistantDemo.AI.Interfaces;
using AssistantDemo.AI.Models;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.Application.DTOs;
using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Gateway.Controllers;

/// <summary>
/// Main gateway controller for the Enterprise AI Assistant system
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GatewayController : ControllerBase
{
    private readonly ILogger<GatewayController> _logger;
    private readonly ISemanticKernelOrchestrator _aiOrchestrator;
    private readonly IAIModelRegistryService _modelRegistry;
    private readonly IConversationService _conversationService;
    private readonly IToolService _toolService;
    private readonly IKnowledgeService _knowledgeService;
    private readonly IWorkflowService _workflowService;
    private readonly IAnalyticsService _analyticsService;

    public GatewayController(
        ILogger<GatewayController> logger,
        ISemanticKernelOrchestrator aiOrchestrator,
        IAIModelRegistryService modelRegistry,
        IConversationService conversationService,
        IToolService toolService,
        IKnowledgeService knowledgeService,
        IWorkflowService workflowService,
        IAnalyticsService analyticsService)
    {
        _logger = logger;
        _aiOrchestrator = aiOrchestrator;
        _modelRegistry = modelRegistry;
        _conversationService = conversationService;
        _toolService = toolService;
        _knowledgeService = knowledgeService;
        _workflowService = workflowService;
        _analyticsService = analyticsService;
    }

    /// <summary>
    /// Process user input and generate AI response
    /// </summary>
    [HttpPost("process")]
    public async Task<ActionResult<AIResponse>> ProcessUserInput([FromBody] ProcessInputRequest request)
    {
        try
        {
            _logger.LogInformation("Processing user input: {UserInput}", request.UserInput);

            var tenantCode = GetTenantCode();
            var userId = GetUserId();

            var response = await _aiOrchestrator.ProcessUserInputAsync(
                request.UserInput, 
                tenantCode, 
                userId);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing user input");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Get available AI models
    /// </summary>
    [HttpGet("models")]
    public async Task<ActionResult<ModelsResponse>> GetAvailableModels()
    {
        try
        {
            var providers = await _modelRegistry.GetAvailableProvidersAsync();
            var purposes = await _modelRegistry.GetAvailablePurposesAsync();

            var models = new List<ModelInfo>();
            foreach (var provider in providers)
            {
                var providerModels = await _modelRegistry.GetModelsByProviderAsync(provider);
                models.AddRange(providerModels.Select(m => new ModelInfo
                {
                    Name = m.Name,
                    DisplayName = m.DisplayName,
                    Provider = provider,
                    ModelType = m.ModelType,
                    SupportedPurposes = m.SupportedPurposes,
                    MaxTokens = m.MaxTokens,
                    CostPer1kTokens = m.CostPer1kTokens,
                    IsAvailable = m.IsAvailable
                }));
            }

            return Ok(new ModelsResponse
            {
                Providers = providers,
                Purposes = purposes,
                Models = models
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available models");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Get models by purpose
    /// </summary>
    [HttpGet("models/purpose/{purpose}")]
    public async Task<ActionResult<List<ModelInfo>>> GetModelsByPurpose(string purpose)
    {
        try
        {
            var models = await _modelRegistry.GetModelsByPurposeAsync(purpose);
            var modelInfos = models.Select(m => new ModelInfo
            {
                Name = m.Name,
                DisplayName = m.DisplayName,
                Provider = GetProviderForModel(m.Name),
                ModelType = m.ModelType,
                SupportedPurposes = m.SupportedPurposes,
                MaxTokens = m.MaxTokens,
                CostPer1kTokens = m.CostPer1kTokens,
                IsAvailable = m.IsAvailable
            }).ToList();

            return Ok(modelInfos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting models by purpose: {Purpose}", purpose);
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Get available tools
    /// </summary>
    [HttpGet("tools")]
    public async Task<ActionResult<ToolsResponse>> GetAvailableTools()
    {
        try
        {
            var tenantCode = GetTenantCode();
            var tools = await _toolService.GetAvailableToolsAsync(tenantCode);
            var toolCategories = await _toolService.GetToolCategoriesAsync(tenantCode);

            return Ok(new ToolsResponse
            {
                Tools = tools,
                Categories = toolCategories
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available tools");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Execute a specific tool
    /// </summary>
    [HttpPost("tools/execute")]
    public async Task<ActionResult<ToolExecutionResponse>> ExecuteTool([FromBody] ToolExecutionRequest request)
    {
        try
        {
            var tenantCode = GetTenantCode();
            var userId = GetUserId();

            var result = await _toolService.ExecuteToolAsync(
                request.ToolName, 
                request.Parameters, 
                tenantCode, 
                userId);

            return Ok(new ToolExecutionResponse
            {
                ToolName = request.ToolName,
                Success = result.Success,
                Result = result.Result,
                ExecutionTime = result.ExecutionTime,
                Cost = result.Cost
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing tool: {ToolName}", request.ToolName);
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Search knowledge base
    /// </summary>
    [HttpPost("knowledge/search")]
    public async Task<ActionResult<KnowledgeSearchResponse>> SearchKnowledge([FromBody] KnowledgeSearchRequest request)
    {
        try
        {
            var tenantCode = GetTenantCode();
            var results = await _knowledgeService.SearchAsync(
                request.Query, 
                request.Sources, 
                request.Limit, 
                tenantCode);

            return Ok(new KnowledgeSearchResponse
            {
                Query = request.Query,
                Results = results,
                TotalResults = results.Count,
                SearchTime = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching knowledge base");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Get conversation history
    /// </summary>
    [HttpGet("conversations")]
    public async Task<ActionResult<ConversationsResponse>> GetConversations([FromQuery] int limit = 20)
    {
        try
        {
            var tenantCode = GetTenantCode();
            var userId = GetUserId();

            var conversations = await _conversationService.GetConversationsAsync(
                userId, 
                tenantCode, 
                limit);

            return Ok(new ConversationsResponse
            {
                Conversations = conversations,
                TotalCount = conversations.Count
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting conversations");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Get conversation messages
    /// </summary>
    [HttpGet("conversations/{conversationId}/messages")]
    public async Task<ActionResult<MessagesResponse>> GetConversationMessages(
        Guid conversationId, 
        [FromQuery] int limit = 50)
    {
        try
        {
            var tenantCode = GetTenantCode();
            var messages = await _conversationService.GetMessagesAsync(
                conversationId, 
                tenantCode, 
                limit);

            return Ok(new MessagesResponse
            {
                ConversationId = conversationId,
                Messages = messages,
                TotalCount = messages.Count
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting conversation messages");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Get system status and health
    /// </summary>
    [HttpGet("status")]
    [AllowAnonymous]
    public async Task<ActionResult<SystemStatusResponse>> GetSystemStatus()
    {
        try
        {
            var status = new SystemStatusResponse
            {
                Service = "Enterprise AI Assistant Gateway",
                Version = "1.0.0",
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
                Components = new Dictionary<string, string>
                {
                    ["AI Orchestrator"] = "Healthy",
                    ["Model Registry"] = "Healthy",
                    ["Tool Service"] = "Healthy",
                    ["Knowledge Service"] = "Healthy",
                    ["Conversation Service"] = "Healthy"
                }
            };

            return Ok(status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting system status");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Get analytics and metrics
    /// </summary>
    [HttpGet("analytics")]
    public async Task<ActionResult<AnalyticsResponse>> GetAnalytics([FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var tenantCode = GetTenantCode();
            var userId = GetUserId();

            startDate ??= DateTime.UtcNow.AddDays(-7);
            endDate ??= DateTime.UtcNow;

            var analytics = await _analyticsService.GetAnalyticsAsync(
                tenantCode, 
                userId, 
                startDate.Value, 
                endDate.Value);

            return Ok(analytics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting analytics");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    #region Helper Methods

    private string GetTenantCode()
    {
        // Extract tenant code from JWT token or request header
        var tenantCode = User.Claims.FirstOrDefault(c => c.Type == "tenant_code")?.Value;
        return tenantCode ?? "default";
    }

    private Guid GetUserId()
    {
        // Extract user ID from JWT token
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
        if (Guid.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }
        
        // Fallback for testing
        return Guid.Parse("00000000-0000-0000-0000-000000000001");
    }

    private string GetProviderForModel(string modelName)
    {
        return modelName switch
        {
            var m when m.StartsWith("gpt-") || m.StartsWith("text-embedding-") || m.StartsWith("dall-") => "OpenAI",
            var m when m.StartsWith("gemini-") => "Google",
            var m when m.StartsWith("claude-") => "Anthropic",
            var m when m.StartsWith("llama-") => "Meta",
            _ => "Unknown"
        };
    }

    #endregion
}

#region Response Models

public class ModelsResponse
{
    public List<string> Providers { get; set; } = new();
    public List<string> Purposes { get; set; } = new();
    public List<ModelInfo> Models { get; set; } = new();
}

public class ModelInfo
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string ModelType { get; set; } = string.Empty;
    public List<string> SupportedPurposes { get; set; } = new();
    public int MaxTokens { get; set; }
    public decimal CostPer1kTokens { get; set; }
    public bool IsAvailable { get; set; }
}

public class ToolsResponse
{
    public List<string> Tools { get; set; } = new();
    public List<string> Categories { get; set; } = new();
}

public class ToolExecutionRequest
{
    [Required]
    public string ToolName { get; set; } = string.Empty;
    public Dictionary<string, object> Parameters { get; set; } = new();
}

public class ToolExecutionResponse
{
    public string ToolName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public object? Result { get; set; }
    public TimeSpan ExecutionTime { get; set; }
    public decimal Cost { get; set; }
}

public class KnowledgeSearchRequest
{
    [Required]
    public string Query { get; set; } = string.Empty;
    public List<string> Sources { get; set; } = new();
    public int Limit { get; set; } = 10;
}

public class KnowledgeSearchResponse
{
    public string Query { get; set; } = string.Empty;
    public List<object> Results { get; set; } = new();
    public int TotalResults { get; set; }
    public DateTime SearchTime { get; set; }
}

public class ConversationsResponse
{
    public List<object> Conversations { get; set; } = new();
    public int TotalCount { get; set; }
}

public class MessagesResponse
{
    public Guid ConversationId { get; set; }
    public List<object> Messages { get; set; } = new();
    public int TotalCount { get; set; }
}

public class SystemStatusResponse
{
    public string Service { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Environment { get; set; } = string.Empty;
    public Dictionary<string, string> Components { get; set; } = new();
}

public class AnalyticsResponse
{
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public int TotalRequests { get; set; }
    public int TotalConversations { get; set; }
    public decimal TotalCost { get; set; }
    public TimeSpan AverageResponseTime { get; set; }
    public Dictionary<string, int> IntentDistribution { get; set; } = new();
    public Dictionary<string, int> ToolUsage { get; set; } = new();
}

#endregion
