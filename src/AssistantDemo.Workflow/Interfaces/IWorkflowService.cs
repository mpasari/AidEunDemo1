using AssistantDemo.Core.Entities;

namespace AssistantDemo.Workflow.Interfaces;

public interface IWorkflowService
{
    Task<Workflow> CreateWorkflowAsync(CreateWorkflowRequest request, string tenantCode, Guid userId);
    Task<Workflow?> GetWorkflowAsync(Guid workflowId, string tenantCode);
    Task<List<Workflow>> GetWorkflowsAsync(string tenantCode, Guid userId, WorkflowFilter filter);
    Task<Workflow> UpdateWorkflowAsync(Guid workflowId, UpdateWorkflowRequest request, string tenantCode, Guid userId);
    Task<bool> DeleteWorkflowAsync(Guid workflowId, string tenantCode, Guid userId);
    Task<WorkflowVersion> CreateVersionAsync(Guid workflowId, CreateVersionRequest request, string tenantCode, Guid userId);
    Task<WorkflowVersion?> GetVersionAsync(Guid workflowId, int versionNumber, string tenantCode);
    Task<WorkflowVersion> PublishVersionAsync(Guid workflowId, int versionNumber, string tenantCode, Guid userId);
    Task<WorkflowValidationResult> ValidateWorkflowAsync(Guid workflowId, int versionNumber, string tenantCode);
    Task<WorkflowExecution> ExecuteWorkflowAsync(Guid workflowId, int versionNumber, Dictionary<string, object> inputs, string tenantCode, Guid userId);
    Task<WorkflowExecution?> GetExecutionAsync(Guid executionId, string tenantCode);
    Task<WorkflowExecutionStatus> GetExecutionStatusAsync(Guid executionId, string tenantCode);
    Task<bool> CancelExecutionAsync(Guid executionId, string tenantCode, Guid userId);
    Task<bool> PauseExecutionAsync(Guid executionId, string tenantCode, Guid userId);
    Task<bool> ResumeExecutionAsync(Guid executionId, string tenantCode, Guid userId);
    Task<List<WorkflowExecution>> GetExecutionHistoryAsync(Guid workflowId, string tenantCode, Guid userId, int limit = 100);
    Task<WorkflowTemplate> CreateTemplateAsync(CreateTemplateRequest request, string tenantCode, Guid userId);
    Task<List<WorkflowTemplate>> GetTemplatesAsync(string tenantCode, Guid userId);
    Task<Workflow> CloneFromTemplateAsync(Guid templateId, string tenantCode, Guid userId);
}

public record CreateWorkflowRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public WorkflowDefinition Definition { get; init; } = new();
    public List<string> Tags { get; init; } = new();
    public bool IsPublic { get; init; } = false;
    public bool IsTemplate { get; init; } = false;
    public string? Category { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record UpdateWorkflowRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public WorkflowDefinition? Definition { get; init; }
    public List<string>? Tags { get; init; }
    public bool? IsPublic { get; init; }
    public string? Category { get; init; }
    public Dictionary<string, object>? Metadata { get; init; }
}

public record CreateVersionRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public WorkflowDefinition Definition { get; init; } = new();
    public string? ChangeLog { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record CreateTemplateRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public WorkflowDefinition Definition { get; init; } = new();
    public List<string> Tags { get; init; } = new();
    public string? Category { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record WorkflowFilter
{
    public string? Name { get; init; }
    public string? Category { get; init; }
    public List<string>? Tags { get; init; }
    public WorkflowStatus? Status { get; init; }
    public bool? IsTemplate { get; init; }
    public bool? IsPublic { get; init; }
    public DateTime? CreatedFrom { get; init; }
    public DateTime? CreatedTo { get; init; }
    public int Skip { get; init; } = 0;
    public int Take { get; init; } = 50;
    public string SortBy { get; init; } = "CreatedAt";
    public string SortOrder { get; init; } = "desc";
}

public record WorkflowTemplate
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string TenantCode { get; init; } = string.Empty;
    public Guid CreatedBy { get; init; }
    public DateTime CreatedAt { get; init; }
    public WorkflowDefinition Definition { get; init; } = new();
    public List<string> Tags { get; init; } = new();
    public Dictionary<string, object> Metadata { get; init; } = new();
    public int UsageCount { get; init; }
    public double AverageRating { get; init; }
}
