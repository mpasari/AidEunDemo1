using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.AI.Models;

public class ProcessInputRequest
{
    [Required]
    [StringLength(1000)]
    public string UserInput { get; set; } = string.Empty;

    public Dictionary<string, object> Context { get; set; } = new();
    public List<string> AvailableTools { get; set; } = new();
    public bool EnableCaching { get; set; } = true;
    public TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(5);
}

public class IntentClassificationRequest
{
    [Required]
    [StringLength(1000)]
    public string UserInput { get; set; } = string.Empty;

    public Dictionary<string, object> Context { get; set; } = new();
}

public class PlanGenerationRequest
{
    [Required]
    [StringLength(1000)]
    public string UserInput { get; set; } = string.Empty;

    [Required]
    public IntentResult Intent { get; set; } = new();

    public List<string> AvailableTools { get; set; } = new();
    public Dictionary<string, object> Context { get; set; } = new();
}

public class PlanOptimizationRequest
{
    [Required]
    public ExecutionPlan Plan { get; set; } = new();

    public Dictionary<string, object> OptimizationOptions { get; set; } = new();
}

public class PlanValidationRequest
{
    [Required]
    public ExecutionPlan Plan { get; set; } = new();
}

public class PlanValidationResult
{
    public Guid PlanId { get; set; }
    public bool IsValid { get; set; }
    public DateTime ValidationTime { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
}

public class ProviderStatusUpdateRequest
{
    [Required]
    public bool IsAvailable { get; set; }

    public string? Reason { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class ExecutionStatusRequest
{
    public Guid ExecutionId { get; set; }
    public bool IncludeDetails { get; set; } = false;
}

public class ExecutionCancelRequest
{
    public string? Reason { get; set; }
    public bool ForceCancel { get; set; } = false;
}

public class AIProcessingOptions
{
    public bool EnableIntentCaching { get; set; } = true;
    public bool EnablePlanCaching { get; set; } = true;
    public bool EnableOptimization { get; set; } = true;
    public bool EnableParallelExecution { get; set; } = true;
    public TimeSpan MaxExecutionTime { get; set; } = TimeSpan.FromMinutes(10);
    public double MaxCost { get; set; } = 1.0; // Maximum cost in dollars
    public Dictionary<string, object> CustomOptions { get; set; } = new();
}
