using AssistantDemo.Core.Entities;

namespace AssistantDemo.Prompts.Interfaces;

public interface IPromptService
{
    Task<SystemPrompt> CreatePromptAsync(CreatePromptRequest request, string tenantCode, Guid userId);
    Task<SystemPrompt?> GetPromptAsync(Guid promptId, string tenantCode);
    Task<List<SystemPrompt>> GetPromptsAsync(string tenantCode, Guid userId, PromptFilter filter);
    Task<SystemPrompt> UpdatePromptAsync(Guid promptId, UpdatePromptRequest request, string tenantCode, Guid userId);
    Task<bool> DeletePromptAsync(Guid promptId, string tenantCode, Guid userId);
    Task<SystemPromptVersion> CreateVersionAsync(Guid promptId, CreatePromptVersionRequest request, string tenantCode, Guid userId);
    Task<SystemPromptVersion?> GetVersionAsync(Guid promptId, int versionNumber, string tenantCode);
    Task<SystemPromptVersion> PublishVersionAsync(Guid promptId, int versionNumber, string tenantCode, Guid userId);
    Task<PromptValidationResult> ValidatePromptAsync(Guid promptId, int versionNumber, string tenantCode);
    Task<PromptTest> CreateTestAsync(Guid promptId, int versionNumber, CreatePromptTestRequest request, string tenantCode, Guid userId);
    Task<PromptTestResult> ExecuteTestAsync(Guid testId, string tenantCode, Guid userId);
    Task<PromptAITest> ExecuteAITestAsync(Guid promptId, int versionNumber, ExecuteAITestRequest request, string tenantCode, Guid userId);
    Task<PromptFeedback> SubmitFeedbackAsync(Guid promptId, int versionNumber, SubmitFeedbackRequest request, string tenantCode, Guid userId);
    Task<PromptTemplate> CreateTemplateAsync(CreatePromptTemplateRequest request, string tenantCode, Guid userId);
    Task<List<PromptTemplate>> GetTemplatesAsync(string tenantCode, Guid userId);
    Task<SystemPrompt> CloneFromTemplateAsync(Guid templateId, string tenantCode, Guid userId);
    Task<string> RenderPromptAsync(Guid promptId, int versionNumber, Dictionary<string, object> variables, string tenantCode);
    Task<PromptExecution> ExecutePromptAsync(Guid promptId, int versionNumber, Dictionary<string, object> variables, string tenantCode, Guid userId);
    Task<List<PromptPerformance>> GetPromptPerformanceAsync(Guid promptId, int versionNumber, string tenantCode, DateTime from, DateTime to);
}

public record CreatePromptRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public List<PromptVariable> Variables { get; init; } = new();
    public List<PromptExample> Examples { get; init; } = new();
    public List<PromptConstraint> Constraints { get; init; } = new();
    public List<string> Tags { get; init; } = new();
    public bool IsPublic { get; init; } = false;
    public bool IsTemplate { get; init; } = false;
    public string? ParentPromptId { get; init; }
    public List<string> SupportedUseCases { get; init; } = new();
    public List<string> SupportedLLMProviders { get; init; } = new();
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record UpdatePromptRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? Category { get; init; }
    public string? Content { get; init; }
    public List<PromptVariable>? Variables { get; init; }
    public List<PromptExample>? Examples { get; init; }
    public List<PromptConstraint>? Constraints { get; init; }
    public List<string>? Tags { get; init; }
    public bool? IsPublic { get; init; }
    public List<string>? SupportedUseCases { get; init; }
    public List<string>? SupportedLLMProviders { get; init; }
    public Dictionary<string, object>? Metadata { get; init; }
}

public record CreatePromptVersionRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public List<PromptVariable> Variables { get; init; } = new();
    public List<PromptExample> Examples { get; init; } = new();
    public List<PromptConstraint> Constraints { get; init; } = new();
    public string? ChangeLog { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record CreatePromptTestRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Dictionary<string, object> TestInputs { get; init; } = new();
    public string ExpectedOutput { get; init; } = string.Empty;
    public Dictionary<string, object> TestMetrics { get; init; } = new();
}

public record ExecuteAITestRequest
{
    public string TestType { get; init; } = string.Empty;
    public string TestDescription { get; init; } = string.Empty;
    public Dictionary<string, object> TestParameters { get; init; } = new();
}

public record SubmitFeedbackRequest
{
    public FeedbackType Type { get; init; }
    public int Rating { get; init; }
    public string? Comment { get; init; }
    public string? Context { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record CreatePromptTemplateRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string TemplateContent { get; init; } = string.Empty;
    public List<PromptVariable> Variables { get; init; } = new();
    public List<PromptExample> Examples { get; init; } = new();
    public List<string> Tags { get; init; } = new();
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record PromptFilter
{
    public string? Name { get; init; }
    public string? Category { get; init; }
    public List<string>? Tags { get; init; }
    public PromptStatus? Status { get; init; }
    public bool? IsTemplate { get; init; }
    public bool? IsPublic { get; init; }
    public List<string>? SupportedUseCases { get; init; }
    public List<string>? SupportedLLMProviders { get; init; }
    public DateTime? CreatedFrom { get; init; }
    public DateTime? CreatedTo { get; init; }
    public int Skip { get; init; } = 0;
    public int Take { get; init; } = 50;
    public string SortBy { get; init; } = "CreatedAt";
    public string SortOrder { get; init; } = "desc";
}
