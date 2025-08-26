using AssistantDemo.Core.Entities;

namespace AssistantDemo.AI.Interfaces;

public interface IPlanService
{
    Task<ExecutionPlan> GeneratePlanAsync(string userInput, IntentResult intent, string tenantCode, Guid userId);
    Task<ExecutionPlan?> GetCachedPlanAsync(string userInput, string tenantCode);
    Task<bool> CachePlanAsync(string userInput, ExecutionPlan plan, string tenantCode);
    Task<ExecutionPlan> OptimizePlanAsync(ExecutionPlan plan);
    Task<bool> ValidatePlanAsync(ExecutionPlan plan);
    Task<List<ExecutionPlan>> GetSimilarPlansAsync(string userInput, string tenantCode);
    
    // Enhanced AI-driven plan generation
    Task<ExecutionPlan> GeneratePlanWithAIAsync(string userInput, IntentResult intent, string tenantCode, Guid userId, ConversationContext context);
    Task<ExecutionPlan> GenerateAdaptivePlanAsync(string userInput, IntentResult intent, string tenantCode, Guid userId, ExecutionContext executionContext);
    Task<ExecutionPlan> RefinePlanBasedOnContextAsync(ExecutionPlan plan, ExecutionContext context, List<StepResult> completedSteps);
    
    // Advanced plan management
    Task<ExecutionPlan> CreateParallelPlanAsync(ExecutionPlan basePlan, List<PlanStep> parallelSteps);
    Task<ExecutionPlan> CreateConditionalPlanAsync(ExecutionPlan basePlan, Dictionary<string, List<PlanStep>> conditionalBranches);
    Task<ExecutionPlan> CreateHumanInTheLoopPlanAsync(ExecutionPlan basePlan, List<HumanInputPoint> inputPoints);
    
    // Plan validation and optimization
    Task<PlanValidationResult> ValidatePlanComprehensiveAsync(ExecutionPlan plan, ExecutionContext context);
    Task<PlanOptimizationResult> OptimizePlanForPerformanceAsync(ExecutionPlan plan, ExecutionContext context);
    Task<PlanOptimizationResult> OptimizePlanForCostAsync(ExecutionPlan plan, ExecutionContext context);
    
    // Plan templates and patterns
    Task<List<PlanTemplate>> GetPlanTemplatesAsync(string intentType, string tenantCode);
    Task<ExecutionPlan> CreatePlanFromTemplateAsync(PlanTemplate template, Dictionary<string, object> parameters);
    Task<bool> SavePlanAsTemplateAsync(ExecutionPlan plan, string templateName, string description);
}

public record PlanGenerationRequest
{
    public string UserInput { get; init; } = string.Empty;
    public IntentResult Intent { get; init; } = new();
    public string TenantCode { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public List<string> AvailableTools { get; init; } = new();
    public Dictionary<string, object> Context { get; init; } = new();
    
    // Enhanced properties
    public ConversationContext? ConversationContext { get; init; }
    public ExecutionContext? ExecutionContext { get; init; }
    public PlanGenerationStrategy Strategy { get; init; } = PlanGenerationStrategy.Standard;
    public bool EnableParallelExecution { get; init; } = true;
    public bool EnableConditionalLogic { get; init; } = true;
    public bool EnableHumanInput { get; init; } = true;
}

public record PlanOptimizationResult
{
    public ExecutionPlan OptimizedPlan { get; init; } = new();
    public List<string> Optimizations { get; init; } = new();
    public TimeSpan EstimatedTimeReduction { get; init; }
    public double CostReduction { get; init; }
    
    // Enhanced optimization properties
    public Dictionary<string, object> OptimizationMetrics { get; init; } = new();
    public List<PlanOptimizationSuggestion> Suggestions { get; init; } = new();
    public PlanOptimizationType OptimizationType { get; init; }
    public double ConfidenceScore { get; init; }
}

public record PlanValidationResult
{
    public bool IsValid { get; init; }
    public List<string> Errors { get; init; } = new();
    public List<string> Warnings { get; init; } = new();
    public List<string> Suggestions { get; init; } = new();
    
    // Enhanced validation properties
    public Dictionary<string, object> ValidationMetrics { get; init; } = new();
    public List<PlanValidationIssue> Issues { get; init; } = new();
    public PlanValidationSeverity Severity { get; init; }
    public string? Summary { get; init; }
}

public record PlanValidationIssue
{
    public string StepId { get; init; } = string.Empty;
    public string StepName { get; init; } = string.Empty;
    public string IssueType { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public PlanValidationSeverity Severity { get; init; }
    public string? Recommendation { get; init; }
    public Dictionary<string, object> Context { get; init; } = new();
}

public record PlanOptimizationSuggestion
{
    public string SuggestionType { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public double ImpactScore { get; init; }
    public string? Implementation { get; init; }
    public Dictionary<string, object> ExpectedBenefits { get; init; } = new();
}

public record HumanInputPoint
{
    public string StepId { get; init; } = string.Empty;
    public string StepName { get; init; } = string.Empty;
    public string Prompt { get; init; } = string.Empty;
    public string InputType { get; init; } = string.Empty; // text, choice, file, etc.
    public bool IsRequired { get; init; } = true;
    public TimeSpan Timeout { get; init; }
    public Dictionary<string, object> ValidationRules { get; init; } = new();
    public string? DefaultValue { get; init; }
}

public record PlanTemplate
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string IntentType { get; init; } = string.Empty;
    public string TenantCode { get; init; } = string.Empty;
    public string TemplateDefinition { get; init; } = string.Empty; // JSON or YAML
    public Dictionary<string, object> Parameters { get; init; } = new();
    public List<string> Tags { get; init; } = new();
    public DateTime CreatedAt { get; init; }
    public DateTime LastUpdated { get; init; }
    public int UsageCount { get; init; }
    public double AverageRating { get; init; }
}

public enum PlanGenerationStrategy
{
    Standard,
    Adaptive,
    TemplateBased,
    LearningBased,
    Hybrid
}

public enum PlanOptimizationType
{
    Performance,
    Cost,
    Reliability,
    UserExperience,
    Mixed
}

public enum PlanValidationSeverity
{
    Info,
    Warning,
    Error,
    Critical
}
