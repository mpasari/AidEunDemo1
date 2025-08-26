using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class SystemPrompt : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // system, intent, planning, execution, evaluation, etc.
    public PromptStatus Status { get; set; }
    public SystemPromptVersion CurrentVersion { get; set; } = new();
    public List<SystemPromptVersion> Versions { get; set; } = new();
    public List<SystemPromptTag> Tags { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
    public bool IsPublic { get; set; }
    public bool IsTemplate { get; set; }
    public string? ParentPromptId { get; set; }
    public List<string> SupportedUseCases { get; set; } = new();
    public List<string> SupportedLLMProviders { get; set; } = new();
    public int UsageCount { get; set; }
    public double AverageEffectivenessScore { get; set; }
    public DateTime? LastUsed { get; set; }
    
    // Additional properties expected by Infrastructure
    public string Content { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? PublishedBy { get; set; }
    public double AverageRating { get; set; }
    public int FeedbackCount { get; set; }
    public User? PublishedByUser { get; set; }
}

public class SystemPromptVersion
{
    public Guid Id { get; set; }
    public Guid SystemPromptId { get; set; }
    public int VersionNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? ChangeLog { get; set; }
    public List<PromptVariable> Variables { get; set; } = new();
    public List<PromptExample> Examples { get; set; } = new();
    public List<PromptConstraint> Constraints { get; set; } = new();
    public PromptValidationResult ValidationResult { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
    public List<PromptFeedback> Feedback { get; set; } = new();
    public double EffectivenessScore { get; set; }
    public int TokenCount { get; set; }
    public string? AITestResult { get; set; }
}

public class PromptVariable
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // string, number, boolean, object, array, etc.
    public string Description { get; set; } = string.Empty;
    public bool Required { get; set; }
    public object? DefaultValue { get; set; }
    public List<string> AllowedValues { get; set; } = new();
    public Dictionary<string, object> Validation { get; set; } = new();
    public string? Placeholder { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class PromptExample
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Dictionary<string, object> InputVariables { get; set; } = new();
    public string ExpectedOutput { get; set; } = string.Empty;
    public string? ActualOutput { get; set; }
    public double? QualityScore { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class PromptConstraint
{
    public string Type { get; set; } = string.Empty; // length, format, content, style, etc.
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Dictionary<string, object> Parameters { get; set; } = new();
    public bool IsEnforced { get; set; }
    public string? ValidationMessage { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class PromptValidationResult
{
    public bool IsValid { get; set; }
    public List<PromptValidationError> Errors { get; set; } = new();
    public List<PromptValidationWarning> Warnings { get; set; } = new();
    public DateTime ValidatedAt { get; set; }
    public Guid ValidatedBy { get; set; }
    public string? Notes { get; set; }
    public Dictionary<string, object> ValidationMetrics { get; set; } = new();
}

public class PromptValidationError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Field { get; set; }
    public string Severity { get; set; } = string.Empty; // error, warning, info
    public int? LineNumber { get; set; }
    public int? ColumnNumber { get; set; }
    public Dictionary<string, object> Context { get; set; } = new();
}

public class PromptValidationWarning
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Field { get; set; }
    public string Severity { get; set; } = string.Empty; // error, warning, info
    public int? LineNumber { get; set; }
    public int? ColumnNumber { get; set; }
    public Dictionary<string, object> Context { get; set; } = new();
}

public class PromptFeedback
{
    public Guid Id { get; set; }
    public Guid PromptVersionId { get; set; }
    public Guid UserId { get; set; }
    public string TenantCode { get; set; } = string.Empty;
    public FeedbackType Type { get; set; }
    public int Rating { get; set; } // 1-5 scale
    public string? Comment { get; set; }
    public string? Context { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsResolved { get; set; }
    public string? Resolution { get; set; }
    public DateTime? ResolvedAt { get; set; }
}

public class PromptTemplate : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public bool IsActive { get; set; }
    public string TemplateContent { get; set; } = string.Empty;
    public List<PromptVariable> Variables { get; set; } = new();
    public List<PromptExample> Examples { get; set; } = new();
    public List<SystemPrompt> DerivedPrompts { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
    public List<PromptTemplateTag> Tags { get; set; } = new();
}

public class PromptTemplateTag
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class SystemPromptTag
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class PromptTest
{
    public Guid Id { get; set; }
    public Guid PromptVersionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Dictionary<string, object> TestInputs { get; set; } = new();
    public string ExpectedOutput { get; set; } = string.Empty;
    public string? ActualOutput { get; set; }
    public TestStatus Status { get; set; }
    public double? QualityScore { get; set; }
    public string? QualityNotes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExecutedAt { get; set; }
    public TimeSpan? ExecutionTime { get; set; }
    public double? Cost { get; set; }
    public Dictionary<string, object> TestMetrics { get; set; } = new();
    public List<PromptTestResult> Results { get; set; } = new();
}

public class PromptTestResult
{
    public Guid Id { get; set; }
    public Guid PromptTestId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public TestResultStatus Status { get; set; }
    public string? ErrorMessage { get; set; }
    public Dictionary<string, object> Inputs { get; set; } = new();
    public string? Output { get; set; }
    public double? QualityScore { get; set; }
    public string? QualityNotes { get; set; }
    public DateTime ExecutedAt { get; set; }
    public TimeSpan ExecutionTime { get; set; }
    public double Cost { get; set; }
    public Dictionary<string, object> Metrics { get; set; } = new();
}

public class PromptAITest
{
    public Guid Id { get; set; }
    public Guid PromptVersionId { get; set; }
    public string TestType { get; set; } = string.Empty; // quality, safety, bias, etc.
    public string TestDescription { get; set; } = string.Empty;
    public Dictionary<string, object> TestParameters { get; set; } = new();
    public string? TestResult { get; set; }
    public double? Score { get; set; }
    public string? Analysis { get; set; }
    public List<string> Issues { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public TestStatus Status { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public enum PromptStatus
{
    Draft,
    Active,
    Inactive,
    Archived,
    Deleted
}

public enum FeedbackType
{
    Quality,
    Clarity,
    Effectiveness,
    Safety,
    Bias,
    General
}

public enum TestStatus
{
    Pending,
    Running,
    Completed,
    Failed,
    Cancelled
}

public enum TestResultStatus
{
    Passed,
    Failed,
    Warning,
    Error,
    Skipped
}

// Prompt Execution Entities
public class PromptExecution
{
    public Guid Id { get; set; }
    public Guid PromptVersionId { get; set; }
    public string TenantCode { get; set; } = string.Empty;
    public Guid ExecutedBy { get; set; }
    public DateTime ExecutedAt { get; set; }
    public Dictionary<string, object> InputVariables { get; set; } = new();
    public string? Output { get; set; }
    public TimeSpan ExecutionTime { get; set; }
    public double Cost { get; set; }
    public string? ErrorMessage { get; set; }
    public bool IsSuccess { get; set; }
    public Dictionary<string, object> ExecutionMetrics { get; set; } = new();
    public string? Context { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class PromptPerformance
{
    public Guid Id { get; set; }
    public Guid PromptVersionId { get; set; }
    public string MetricName { get; set; } = string.Empty;
    public double Value { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime MeasuredAt { get; set; }
    public string? Context { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}
