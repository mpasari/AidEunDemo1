using AssistantDemo.AI.Interfaces;
using AssistantDemo.AI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.AI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AIController : ControllerBase
{
    private readonly ILogger<AIController> _logger;
    private readonly IAIOrchestratorService _aiOrchestratorService;
    private readonly IIntentService _intentService;
    private readonly IPlanService _planService;
    private readonly IAIRouterService _aiRouterService;

    public AIController(
        ILogger<AIController> logger,
        IAIOrchestratorService aiOrchestratorService,
        IIntentService intentService,
        IPlanService planService,
        IAIRouterService aiRouterService)
    {
        _logger = logger;
        _aiOrchestratorService = aiOrchestratorService;
        _intentService = intentService;
        _planService = planService;
        _aiRouterService = aiRouterService;
    }

    [HttpPost("process")]
    public async Task<ActionResult<AIResponse>> ProcessUserInput([FromBody] ProcessInputRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = GetUserIdFromToken();
            var tenantCode = GetTenantCodeFromToken();

            _logger.LogInformation("Processing user input: {UserInput} for user: {UserId}", request.UserInput, userId);

            var response = await _aiOrchestratorService.ProcessUserInputAsync(
                request.UserInput,
                tenantCode,
                userId);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing user input");
            return StatusCode(500, new { error = "An error occurred while processing your request" });
        }
    }

    [HttpPost("intent/classify")]
    public async Task<ActionResult<IntentResult>> ClassifyIntent([FromBody] IntentClassificationRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = GetUserIdFromToken();
            var tenantCode = GetTenantCodeFromToken();

            _logger.LogInformation("Classifying intent for input: {UserInput}", request.UserInput);

            var intent = await _intentService.ClassifyIntentAsync(
                request.UserInput,
                tenantCode,
                userId);

            return Ok(intent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error classifying intent");
            return StatusCode(500, new { error = "An error occurred during intent classification" });
        }
    }

    [HttpPost("plan/generate")]
    public async Task<ActionResult<ExecutionPlan>> GeneratePlan([FromBody] PlanGenerationRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = GetUserIdFromToken();
            var tenantCode = GetTenantCodeFromToken();

            _logger.LogInformation("Generating plan for intent: {IntentType}", request.Intent.IntentType);

            var plan = await _planService.GeneratePlanAsync(
                request.UserInput,
                request.Intent,
                tenantCode,
                userId);

            return Ok(plan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating plan");
            return StatusCode(500, new { error = "An error occurred during plan generation" });
        }
    }

    [HttpPost("plan/optimize")]
    public async Task<ActionResult<ExecutionPlan>> OptimizePlan([FromBody] PlanOptimizationRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Optimizing plan: {PlanId}", request.Plan.Id);

            var optimizedPlan = await _planService.OptimizePlanAsync(request.Plan);

            return Ok(optimizedPlan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error optimizing plan");
            return StatusCode(500, new { error = "An error occurred during plan optimization" });
        }
    }

    [HttpPost("plan/validate")]
    public async Task<ActionResult<PlanValidationResult>> ValidatePlan([FromBody] PlanValidationRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Validating plan: {PlanId}", request.Plan.Id);

            var isValid = await _planService.ValidatePlanAsync(request.Plan);

            var result = new PlanValidationResult
            {
                PlanId = request.Plan.Id,
                IsValid = isValid,
                ValidationTime = DateTime.UtcNow,
                Errors = isValid ? new List<string>() : new List<string> { "Plan validation failed" }
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating plan");
            return StatusCode(500, new { error = "An error occurred during plan validation" });
        }
    }

    [HttpGet("intent/examples/{intentType}")]
    public async Task<ActionResult<List<IntentExample>>> GetIntentExamples(string intentType)
    {
        try
        {
            _logger.LogInformation("Getting examples for intent type: {IntentType}", intentType);

            var examples = await _intentService.GetIntentExamplesAsync(intentType);

            return Ok(examples);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting intent examples");
            return StatusCode(500, new { error = "An error occurred while retrieving intent examples" });
        }
    }

    [HttpGet("providers")]
    public async Task<ActionResult<List<LLMProvider>>> GetAvailableProviders()
    {
        try
        {
            var tenantCode = GetTenantCodeFromToken();

            _logger.LogInformation("Getting available LLM providers for tenant: {TenantCode}", tenantCode);

            var providers = await _aiRouterService.GetAvailableProvidersAsync(tenantCode);

            return Ok(providers);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available providers");
            return StatusCode(500, new { error = "An error occurred while retrieving providers" });
        }
    }

    [HttpPost("providers/{providerId}/status")]
    public async Task<ActionResult> UpdateProviderStatus(string providerId, [FromBody] ProviderStatusUpdateRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Updating provider {ProviderId} status to: {IsAvailable}", providerId, request.IsAvailable);

            var success = await _aiRouterService.UpdateProviderStatusAsync(providerId, request.IsAvailable);

            if (success)
            {
                return Ok(new { message = "Provider status updated successfully" });
            }
            else
            {
                return BadRequest(new { error = "Failed to update provider status" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating provider status");
            return StatusCode(500, new { error = "An error occurred while updating provider status" });
        }
    }

    [HttpGet("execution/{executionId}/status")]
    public async Task<ActionResult<ExecutionStatus>> GetExecutionStatus(Guid executionId)
    {
        try
        {
            _logger.LogInformation("Getting execution status: {ExecutionId}", executionId);

            var status = await _aiOrchestratorService.GetStatusAsync(executionId);

            return Ok(status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting execution status");
            return StatusCode(500, new { error = "An error occurred while retrieving execution status" });
        }
    }

    [HttpPost("execution/{executionId}/cancel")]
    public async Task<ActionResult> CancelExecution(Guid executionId)
    {
        try
        {
            _logger.LogInformation("Cancelling execution: {ExecutionId}", executionId);

            var success = await _aiOrchestratorService.CancelExecutionAsync(executionId);

            if (success)
            {
                return Ok(new { message = "Execution cancelled successfully" });
            }
            else
            {
                return BadRequest(new { error = "Failed to cancel execution" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling execution");
            return StatusCode(500, new { error = "An error occurred while cancelling execution" });
        }
    }

    [HttpGet("health")]
    public ActionResult Health()
    {
        return Ok(new { status = "healthy", service = "AI", timestamp = DateTime.UtcNow });
    }

    private Guid GetUserIdFromToken()
    {
        var userIdClaim = User.FindFirst("user_id")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new InvalidOperationException("Invalid user ID in token");
        }
        return userId;
    }

    private string GetTenantCodeFromToken()
    {
        var tenantCode = User.FindFirst("tenant_code")?.Value;
        if (string.IsNullOrEmpty(tenantCode))
        {
            throw new InvalidOperationException("Invalid tenant code in token");
        }
        return tenantCode;
    }
}
