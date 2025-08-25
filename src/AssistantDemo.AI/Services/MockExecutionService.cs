using AssistantDemo.AI.Interfaces;
using AssistantDemo.Core.Entities;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.AI.Services;

public class MockExecutionService : IExecutionService
{
    private readonly ILogger<MockExecutionService> _logger;
    private readonly Dictionary<Guid, ExecutionContext> _executions;

    public MockExecutionService(ILogger<MockExecutionService> logger)
    {
        _logger = logger;
        _executions = new Dictionary<Guid, ExecutionContext>();
    }

    public async Task<ExecutionResult> ExecutePlanAsync(ExecutionPlan plan, string tenantCode, Guid userId)
    {
        try
        {
            _logger.LogInformation("Executing plan: {PlanId} for user: {UserId}", plan.Id, userId);

            var executionId = Guid.NewGuid();
            var startTime = DateTime.UtcNow;

            // Create execution context
            var context = new ExecutionContext
            {
                ExecutionId = executionId,
                TenantCode = tenantCode,
                UserId = userId,
                Variables = new Dictionary<string, object>(),
                Results = new Dictionary<string, object>(),
                Errors = new List<string>(),
                StartedAt = startTime,
                Timeout = TimeSpan.FromMinutes(5)
            };

            _executions[executionId] = context;

            // Simulate plan execution
            var stepResults = new List<StepResult>();
            var totalCost = 0.0;

            foreach (var step in plan.Steps)
            {
                var stepResult = await ExecuteStepAsync(step, context);
                stepResults.Add(stepResult);
                totalCost += stepResult.Cost;

                // Simulate some execution time
                await Task.Delay(100);
            }

            var executionResult = new ExecutionResult
            {
                ExecutionId = executionId,
                Status = ExecutionStatus.Completed,
                StepResults = stepResults,
                FinalResult = $"Successfully executed plan: {plan.Name}",
                Errors = new List<string>(),
                TotalExecutionTime = DateTime.UtcNow - startTime,
                TotalCost = totalCost,
                CompletedAt = DateTime.UtcNow,
                RequiresHumanInput = false
            };

            _logger.LogInformation("Plan execution completed: {ExecutionId}", executionId);
            return executionResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing plan: {PlanId}", plan.Id);
            return new ExecutionResult
            {
                ExecutionId = Guid.NewGuid(),
                Status = ExecutionStatus.Failed,
                StepResults = new List<StepResult>(),
                FinalResult = null,
                Errors = new List<string> { ex.Message },
                TotalExecutionTime = TimeSpan.Zero,
                TotalCost = 0.0,
                CompletedAt = DateTime.UtcNow,
                RequiresHumanInput = false
            };
        }
    }

    public async Task<ExecutionResult> ExecuteStepAsync(PlanStep step, ExecutionContext context)
    {
        try
        {
            _logger.LogInformation("Executing step: {StepName} for execution: {ExecutionId}", step.Name, context.ExecutionId);

            var startTime = DateTime.UtcNow();
            var stepId = Guid.NewGuid();

            // Simulate step execution
            await Task.Delay((int)step.EstimatedExecutionTime.TotalMilliseconds);

            var stepResult = new StepResult
            {
                StepId = stepId,
                StepName = step.Name,
                Status = ExecutionStatus.Completed,
                Result = $"Step '{step.Name}' completed successfully",
                Errors = new List<string>(),
                ExecutionTime = DateTime.UtcNow - startTime,
                Cost = step.EstimatedCost,
                StartedAt = startTime,
                CompletedAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    ["tool_name"] = step.ToolName,
                    ["execution_type"] = step.ExecutionType.ToString(),
                    ["parameters"] = step.Parameters
                }
            };

            // Update context with step result
            context.Results[step.Name] = stepResult.Result;

            _logger.LogInformation("Step execution completed: {StepName}", step.Name);
            return stepResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing step: {StepName}", step.Name);
            return new StepResult
            {
                StepId = Guid.NewGuid(),
                StepName = step.Name,
                Status = ExecutionStatus.Failed,
                Result = null,
                Errors = new List<string> { ex.Message },
                ExecutionTime = TimeSpan.Zero,
                Cost = 0.0,
                StartedAt = DateTime.UtcNow,
                CompletedAt = null,
                Metadata = new Dictionary<string, object>
                {
                    ["error"] = ex.Message,
                    ["error_type"] = "execution_error"
                }
            };
        }
    }

    public async Task<bool> PauseExecutionAsync(Guid executionId)
    {
        await Task.Delay(1); // Simulate async operation
        
        if (_executions.TryGetValue(executionId, out var context))
        {
            _logger.LogInformation("Execution paused: {ExecutionId}", executionId);
            return true;
        }

        return false;
    }

    public async Task<bool> ResumeExecutionAsync(Guid executionId)
    {
        await Task.Delay(1); // Simulate async operation
        
        if (_executions.TryGetValue(executionId, out var context))
        {
            _logger.LogInformation("Execution resumed: {ExecutionId}", executionId);
            return true;
        }

        return false;
    }

    public async Task<bool> CancelExecutionAsync(Guid executionId)
    {
        await Task.Delay(1); // Simulate async operation
        
        var removed = _executions.Remove(executionId);
        if (removed)
        {
            _logger.LogInformation("Execution cancelled: {ExecutionId}", executionId);
        }

        return removed;
    }

    public async Task<ExecutionStatus> GetExecutionStatusAsync(Guid executionId)
    {
        await Task.Delay(1); // Simulate async operation
        
        if (_executions.ContainsKey(executionId))
        {
            return ExecutionStatus.Running;
        }

        return ExecutionStatus.Failed;
    }

    public async Task<List<ExecutionResult>> GetExecutionHistoryAsync(string tenantCode, Guid userId, int limit = 100)
    {
        // TODO: Implement execution history retrieval
        await Task.Delay(1); // Simulate async operation
        return new List<ExecutionResult>();
    }
}
