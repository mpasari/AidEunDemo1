using AssistantDemo.AI.Interfaces;
using AssistantDemo.Core.Entities;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.AI.Services;

public class AIOrchestratorService : IAIOrchestratorService
{
    private readonly ILogger<AIOrchestratorService> _logger;
    private readonly IIntentService _intentService;
    private readonly IPlanService _planService;
    private readonly IExecutionService _executionService;
    private readonly IAIRouterService _aiRouterService;
    private readonly Dictionary<Guid, ExecutionContext> _activeExecutions;

    public AIOrchestratorService(
        ILogger<AIOrchestratorService> logger,
        IIntentService intentService,
        IPlanService planService,
        IExecutionService executionService,
        IAIRouterService aiRouterService)
    {
        _logger = logger;
        _intentService = intentService;
        _planService = planService;
        _executionService = executionService;
        _aiRouterService = aiRouterService;
        _activeExecutions = new Dictionary<Guid, ExecutionContext>();
    }

    public async Task<AIResponse> ProcessUserInputAsync(string userInput, string tenantCode, Guid userId)
    {
        var startTime = DateTime.UtcNow;
        var totalCost = 0.0;

        try
        {
            _logger.LogInformation("Processing user input: {UserInput} for tenant: {TenantCode}", userInput, tenantCode);

            // Step 1: Intent Classification
            var intent = await ClassifyIntent(userInput, tenantCode, userId);
            totalCost += 0.001; // Intent classification cost

            // Step 2: Plan Generation
            var plan = await GeneratePlan(userInput, intent, tenantCode, userId);
            totalCost += 0.002; // Plan generation cost

            // Step 3: Plan Validation
            var isValid = await _planService.ValidatePlanAsync(plan);
            if (!isValid)
            {
                _logger.LogWarning("Generated plan is invalid for input: {UserInput}", userInput);
                return CreateErrorResponse(userInput, intent, plan, "Generated plan is invalid", startTime, totalCost);
            }

            // Step 4: Plan Optimization
            var optimizedPlan = await _planService.OptimizePlanAsync(plan);
            totalCost += 0.001; // Plan optimization cost

            // Step 5: Execute Plan
            var executionResult = await _executionService.ExecutePlanAsync(optimizedPlan, tenantCode, userId);
            totalCost += executionResult.TotalCost;

            // Step 6: Generate Response
            var response = await GenerateResponse(userInput, intent, optimizedPlan, executionResult, startTime, totalCost);

            _logger.LogInformation("Successfully processed user input in {ProcessingTime}ms", response.ProcessingTime.TotalMilliseconds);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing user input: {UserInput}", userInput);
            return CreateErrorResponse(userInput, new IntentResult(), null, ex.Message, startTime, totalCost);
        }
    }

    public async Task<AIResponse> ContinueExecutionAsync(Guid executionId, string? humanInput = null)
    {
        try
        {
            _logger.LogInformation("Continuing execution: {ExecutionId}", executionId);

            if (!_activeExecutions.TryGetValue(executionId, out var context))
            {
                throw new InvalidOperationException($"Execution {executionId} not found");
            }

            // Update context with human input if provided
            if (!string.IsNullOrEmpty(humanInput))
            {
                context.Variables["human_input"] = humanInput;
            }

            // Continue execution
            var executionResult = await _executionService.ExecutePlanAsync(
                new ExecutionPlan(), // TODO: Get actual plan from context
                context.TenantCode,
                context.UserId);

            // Generate response for continued execution
            var response = new AIResponse
            {
                ResponseId = Guid.NewGuid(),
                UserInput = humanInput ?? "Continued execution",
                Intent = new IntentResult(),
                Plan = null,
                ExecutionResult = executionResult,
                Response = "Execution continued successfully",
                SuggestedActions = new List<string> { "Continue", "Pause", "Cancel" },
                RequiresHumanInput = false,
                CreatedAt = DateTime.UtcNow,
                ProcessingTime = DateTime.UtcNow - context.StartedAt,
                TotalCost = executionResult.TotalCost,
                Metadata = new Dictionary<string, object>
                {
                    ["execution_id"] = executionId,
                    ["continued"] = true
                }
            };

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error continuing execution: {ExecutionId}", executionId);
            throw;
        }
    }

    public async Task<ExecutionStatus> GetStatusAsync(Guid executionId)
    {
        try
        {
            return await _executionService.GetExecutionStatusAsync(executionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting execution status: {ExecutionId}", executionId);
            return ExecutionStatus.Failed;
        }
    }

    public async Task<bool> CancelExecutionAsync(Guid executionId)
    {
        try
        {
            var result = await _executionService.CancelExecutionAsync(executionId);
            if (result)
            {
                _activeExecutions.Remove(executionId);
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling execution: {ExecutionId}", executionId);
            return false;
        }
    }

    public async Task<List<AIResponse>> GetConversationHistoryAsync(string tenantCode, Guid userId, int limit = 50)
    {
        // TODO: Implement conversation history retrieval from database
        await Task.Delay(1); // Simulate async operation
        return new List<AIResponse>();
    }

    private async Task<IntentResult> ClassifyIntent(string userInput, string tenantCode, Guid userId)
    {
        try
        {
            // Check cache first
            var cachedIntent = await _intentService.GetCachedIntentAsync(userInput, tenantCode);
            if (cachedIntent != null)
            {
                _logger.LogInformation("Using cached intent for input: {UserInput}", userInput);
                return cachedIntent;
            }

            // Perform intent classification
            var intent = await _intentService.ClassifyIntentAsync(userInput, tenantCode, userId);

            // Cache the result
            await _intentService.CacheIntentAsync(userInput, intent, tenantCode);

            return intent;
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

    private async Task<ExecutionPlan> GeneratePlan(string userInput, IntentResult intent, string tenantCode, Guid userId)
    {
        try
        {
            // Check cache first
            var cachedPlan = await _planService.GetCachedPlanAsync(userInput, tenantCode);
            if (cachedPlan != null)
            {
                _logger.LogInformation("Using cached plan for input: {UserInput}", userInput);
                return cachedPlan;
            }

            // Generate new plan
            var plan = await _planService.GeneratePlanAsync(userInput, intent, tenantCode, userId);

            // Cache the plan
            await _planService.CachePlanAsync(userInput, plan, tenantCode);

            return plan;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during plan generation");
            return new ExecutionPlan
            {
                Id = Guid.NewGuid(),
                Name = "Error Plan",
                Description = "Error occurred during plan generation",
                UserInput = userInput,
                IntentType = intent.IntentType,
                TenantId = Guid.Empty,
                CreatedBy = userId.ToString(),
                CreatedAt = DateTime.UtcNow,
                Status = PlanStatus.Error,
                EstimatedExecutionTime = TimeSpan.Zero,
                EstimatedCost = 0.0,
                Steps = new List<PlanStep>()
            };
        }
    }

    private async Task<string> GenerateResponse(string userInput, IntentResult intent, ExecutionPlan plan, ExecutionResult executionResult, DateTime startTime, double totalCost)
    {
        try
        {
            var processingTime = DateTime.UtcNow - startTime;

            // Generate response based on execution result
            if (executionResult.Status == ExecutionStatus.Completed)
            {
                return $"Successfully completed your request: '{userInput}'. The execution took {executionResult.TotalExecutionTime.TotalSeconds:F1} seconds and cost ${executionResult.TotalCost:F4}.";
            }
            else if (executionResult.Status == ExecutionStatus.Failed)
            {
                return $"Failed to complete your request: '{userInput}'. Errors: {string.Join(", ", executionResult.Errors)}.";
            }
            else if (executionResult.Status == ExecutionStatus.WaitingForHumanInput)
            {
                return $"Your request '{userInput}' requires additional input: {executionResult.HumanInputPrompt}";
            }
            else
            {
                return $"Your request '{userInput}' is being processed. Current status: {executionResult.Status}";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating response");
            return $"An error occurred while processing your request: '{userInput}'. Please try again.";
        }
    }

    private AIResponse CreateErrorResponse(string userInput, IntentResult intent, ExecutionPlan? plan, string errorMessage, DateTime startTime, double totalCost)
    {
        var processingTime = DateTime.UtcNow - startTime;

        return new AIResponse
        {
            ResponseId = Guid.NewGuid(),
            UserInput = userInput,
            Intent = intent,
            Plan = plan,
            ExecutionResult = null,
            Response = $"Error: {errorMessage}",
            SuggestedActions = new List<string> { "Retry", "Contact Support" },
            RequiresHumanInput = true,
            HumanInputPrompt = "Please provide more details or try rephrasing your request.",
            CreatedAt = DateTime.UtcNow,
            ProcessingTime = processingTime,
            TotalCost = totalCost,
            Metadata = new Dictionary<string, object>
            {
                ["error"] = errorMessage,
                ["error_type"] = "processing_error"
            }
        };
    }
}
