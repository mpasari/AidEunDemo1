using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AssistantDemo.AI.Interfaces;
using AssistantDemo.AI.Models;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.AI.Controllers;

/// <summary>
/// Controller for Semantic Kernel-based AI orchestration
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SemanticKernelOrchestratorController : ControllerBase
{
    private readonly ISemanticKernelOrchestrator _orchestrator;
    private readonly ILogger<SemanticKernelOrchestratorController> _logger;

    public SemanticKernelOrchestratorController(
        ISemanticKernelOrchestrator orchestrator,
        ILogger<SemanticKernelOrchestratorController> logger)
    {
        _orchestrator = orchestrator;
        _logger = logger;
    }

    /// <summary>
    /// Process user input using Semantic Kernel
    /// </summary>
    [HttpPost("process")]
    public async Task<ActionResult<AIResponse>> ProcessUserInput([FromBody] ProcessUserInputRequest request)
    {
        try
        {
            var response = await _orchestrator.ProcessUserInputAsync(
                request.UserInput, 
                request.TenantCode, 
                request.UserId);
            
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing user input");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Process user input with conversation context
    /// </summary>
    [HttpPost("process-with-context")]
    public async Task<ActionResult<AIResponse>> ProcessUserInputWithContext([FromBody] ProcessUserInputWithContextRequest request)
    {
        try
        {
            var response = await _orchestrator.ProcessUserInputWithSemanticKernelAsync(
                request.UserInput, 
                request.TenantCode, 
                request.UserId, 
                request.ConversationContext);
            
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing user input with context");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Continue execution with optional human input
    /// </summary>
    [HttpPost("continue-execution")]
    public async Task<ActionResult<AIResponse>> ContinueExecution([FromBody] ContinueExecutionRequest request)
    {
        try
        {
            var response = await _orchestrator.ContinueExecutionAsync(
                request.ExecutionId, 
                request.HumanInput);
            
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error continuing execution");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Get execution status
    /// </summary>
    [HttpGet("execution/{executionId}/status")]
    public async Task<ActionResult<ExecutionStatus>> GetExecutionStatus(Guid executionId)
    {
        try
        {
            var status = await _orchestrator.GetStatusAsync(executionId);
            return Ok(status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting execution status");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Cancel execution
    /// </summary>
    [HttpPost("execution/{executionId}/cancel")]
    public async Task<ActionResult<bool>> CancelExecution(Guid executionId)
    {
        try
        {
            var result = await _orchestrator.CancelExecutionAsync(executionId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling execution");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Build conversation context
    /// </summary>
    [HttpPost("conversation/context")]
    public async Task<ActionResult<ConversationContext>> BuildConversationContext([FromBody] BuildContextRequest request)
    {
        try
        {
            var context = await _orchestrator.BuildConversationContextAsync(
                request.TenantCode, 
                request.UserId, 
                request.MaxMessages);
            
            return Ok(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error building conversation context");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Summarize conversation with AI
    /// </summary>
    [HttpPost("conversation/summarize")]
    public async Task<ActionResult<string>> SummarizeConversation([FromBody] SummarizeConversationRequest request)
    {
        try
        {
            var summary = await _orchestrator.SummarizeConversationWithAIAsync(
                request.Messages, 
                request.MaxTokens);
            
            return Ok(new { summary });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error summarizing conversation");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Classify intent using Semantic Kernel
    /// </summary>
    [HttpPost("intent/classify")]
    public async Task<ActionResult<IntentResult>> ClassifyIntent([FromBody] ClassifyIntentRequest request)
    {
        try
        {
            var intent = await _orchestrator.ClassifyIntentWithSemanticKernelAsync(
                request.UserInput, 
                request.TenantCode, 
                request.UserId, 
                request.Context);
            
            return Ok(intent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error classifying intent");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Identify tools using Semantic Kernel
    /// </summary>
    [HttpPost("tools/identify")]
    public async Task<ActionResult<List<ToolMatch>>> IdentifyTools([FromBody] IdentifyToolsRequest request)
    {
        try
        {
            var tools = await _orchestrator.IdentifyToolsWithSemanticKernelAsync(
                request.UserInput, 
                request.Intent, 
                request.TenantCode);
            
            return Ok(tools);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error identifying tools");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Generate intelligent plan using Semantic Kernel
    /// </summary>
    [HttpPost("plan/generate")]
    public async Task<ActionResult<ExecutionPlan>> GeneratePlan([FromBody] GeneratePlanRequest request)
    {
        try
        {
            var plan = await _orchestrator.GenerateIntelligentPlanAsync(
                request.UserInput, 
                request.Intent, 
                request.TenantCode, 
                request.UserId, 
                request.Context);
            
            return Ok(plan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating plan");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Execute plan using Semantic Kernel
    /// </summary>
    [HttpPost("plan/execute")]
    public async Task<ActionResult<ExecutionResult>> ExecutePlan([FromBody] ExecutePlanRequest request)
    {
        try
        {
            var result = await _orchestrator.ExecutePlanWithSemanticKernelAsync(
                request.Plan, 
                request.TenantCode, 
                request.UserId);
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing plan");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Get available tools
    /// </summary>
    [HttpGet("tools/{tenantCode}")]
    public async Task<ActionResult<List<string>>> GetAvailableTools(string tenantCode)
    {
        try
        {
            var tools = await _orchestrator.GetAvailableToolsAsync(tenantCode);
            return Ok(tools);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available tools");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Register a tool
    /// </summary>
    [HttpPost("tools/register")]
    public async Task<ActionResult<bool>> RegisterTool([FromBody] RegisterToolRequest request)
    {
        try
        {
            var result = await _orchestrator.RegisterToolAsync(
                request.TenantCode, 
                request.ToolName, 
                request.ToolInstance);
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering tool");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Test Semantic Kernel connection
    /// </summary>
    [HttpPost("test-connection/{tenantCode}")]
    public async Task<ActionResult<bool>> TestConnection(string tenantCode)
    {
        try
        {
            var result = await _orchestrator.TestSemanticKernelConnectionAsync(tenantCode);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing connection");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    /// <summary>
    /// Get orchestration metrics
    /// </summary>
    [HttpGet("metrics/{tenantCode}/{userId}")]
    public async Task<ActionResult<OrchestrationMetrics>> GetMetrics(
        string tenantCode, 
        Guid userId, 
        [FromQuery] DateTime startDate, 
        [FromQuery] DateTime endDate)
    {
        try
        {
            var metrics = await _orchestrator.GetOrchestrationMetricsAsync(tenantCode, userId, startDate, endDate);
            return Ok(metrics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting metrics");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }
}

// Request/Response models
public record ProcessUserInputRequest
{
    public string UserInput { get; init; } = string.Empty;
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
}

public record ProcessUserInputWithContextRequest
{
    public string UserInput { get; init; } = string.Empty;
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public ConversationContext? ConversationContext { get; init; }
}

public record ContinueExecutionRequest
{
    public Guid ExecutionId { get; init; }
    public string? HumanInput { get; init; }
}

public record BuildContextRequest
{
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public int MaxMessages { get; init; } = 50;
}

public record SummarizeConversationRequest
{
    public List<ConversationMessage> Messages { get; init; } = new();
    public int MaxTokens { get; init; } = 1000;
}

public record ClassifyIntentRequest
{
    public string UserInput { get; init; } = string.Empty;
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public ConversationContext Context { get; init; } = new();
}

public record IdentifyToolsRequest
{
    public string UserInput { get; init; } = string.Empty;
    public IntentResult Intent { get; init; } = new();
    public string TenantCode { get; init; } = string.Empty;
}

public record GeneratePlanRequest
{
    public string UserInput { get; init; } = string.Empty;
    public IntentResult Intent { get; init; } = new();
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public ConversationContext Context { get; init; } = new();
}

public record ExecutePlanRequest
{
    public ExecutionPlan Plan { get; init; } = new();
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
}

public record RegisterToolRequest
{
    public string TenantCode { get; init; } = string.Empty;
    public string ToolName { get; init; } = string.Empty;
    public object ToolInstance { get; init; } = new();
}
