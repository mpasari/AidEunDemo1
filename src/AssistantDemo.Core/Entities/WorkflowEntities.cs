using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class Workflow : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public WorkflowStatus Status { get; set; }
    public WorkflowVersion CurrentVersion { get; set; } = new();
    public List<WorkflowVersion> Versions { get; set; } = new();
    public List<WorkflowExecution> Executions { get; set; } = new();
    public List<WorkflowStep> Steps { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
    public List<WorkflowTag> Tags { get; set; } = new();
    public bool IsPublic { get; set; }
    public bool IsTemplate { get; set; }
    public string? Category { get; set; }
    public int ExecutionCount { get; set; }
    public double AverageExecutionTime { get; set; }
    public double SuccessRate { get; set; }
    
    // Additional properties expected by Infrastructure
    public string Version { get; set; } = string.Empty;
    public string WorkflowType { get; set; } = string.Empty;
    public string Definition { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? PublishedBy { get; set; }
    public User? PublishedByUser { get; set; }
}

public class WorkflowVersion
{
    public Guid Id { get; set; }
    public Guid WorkflowId { get; set; }
    public int VersionNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public bool IsActive { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? ChangeLog { get; set; }
    public WorkflowDefinition Definition { get; set; } = new();
    public List<WorkflowValidationResult> ValidationResults { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class WorkflowDefinition
{
    public List<WorkflowNode> Nodes { get; set; } = new();
    public List<WorkflowConnection> Connections { get; set; } = new();
    public Dictionary<string, object> Variables { get; set; } = new();
    public List<WorkflowInput> Inputs { get; set; } = new();
    public List<WorkflowOutput> Outputs { get; set; } = new();
    public WorkflowSettings Settings { get; set; } = new();
    public List<WorkflowTrigger> Triggers { get; set; } = new();
    public Dictionary<string, object> Configuration { get; set; } = new();
}

public class WorkflowNode
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // start, end, action, decision, loop, human_input, etc.
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Position Position { get; set; } = new();
    public Size Size { get; set; } = new();
    public Dictionary<string, object> Properties { get; set; } = new();
    public List<WorkflowPort> InputPorts { get; set; } = new();
    public List<WorkflowPort> OutputPorts { get; set; } = new();
    public WorkflowNodeConfiguration Configuration { get; set; } = new();
    public List<WorkflowValidationRule> ValidationRules { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class WorkflowConnection
{
    public string Id { get; set; } = string.Empty;
    public string SourceNodeId { get; set; } = string.Empty;
    public string SourcePortId { get; set; } = string.Empty;
    public string TargetNodeId { get; set; } = string.Empty;
    public string TargetPortId { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public List<Position> Waypoints { get; set; } = new();
    public WorkflowConnectionType Type { get; set; }
    public Dictionary<string, object> Properties { get; set; } = new();
    public WorkflowCondition? Condition { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class WorkflowPort
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // string, number, boolean, object, array, etc.
    public bool Required { get; set; }
    public object? DefaultValue { get; set; }
    public string? Description { get; set; }
    public List<string> AllowedValues { get; set; } = new();
    public Dictionary<string, object> Validation { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class WorkflowCondition
{
    public string Type { get; set; } = string.Empty; // expression, rule, custom
    public string Expression { get; set; } = string.Empty;
    public List<WorkflowRule> Rules { get; set; } = new();
    public string? CustomLogic { get; set; }
    public Dictionary<string, object> Parameters { get; set; } = new();
}

public class WorkflowRule
{
    public string Field { get; set; } = string.Empty;
    public string Operator { get; set; } = string.Empty; // equals, not_equals, greater_than, less_than, contains, etc.
    public object Value { get; set; } = new();
    public string? LogicalOperator { get; set; } // AND, OR
}

public class WorkflowInput
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool Required { get; set; }
    public object? DefaultValue { get; set; }
    public List<string> AllowedValues { get; set; } = new();
    public Dictionary<string, object> Validation { get; set; } = new();
}

public class WorkflowOutput
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Mapping { get; set; }
    public Dictionary<string, object> Transformation { get; set; } = new();
}

public class WorkflowSettings
{
    public TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(30);
    public int MaxRetries { get; set; } = 3;
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(5);
    public bool EnableLogging { get; set; } = true;
    public bool EnableMetrics { get; set; } = true;
    public bool EnableAuditing { get; set; } = true;
    public List<string> AllowedTools { get; set; } = new();
    public Dictionary<string, object> Security { get; set; } = new();
    public Dictionary<string, object> Performance { get; set; } = new();
}

public class WorkflowTrigger
{
    public string Type { get; set; } = string.Empty; // manual, scheduled, webhook, event, api
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Dictionary<string, object> Configuration { get; set; } = new();
    public bool IsActive { get; set; }
    public DateTime? LastTriggered { get; set; }
    public int TriggerCount { get; set; }
}

public class WorkflowNodeConfiguration
{
    public string ToolName { get; set; } = string.Empty;
    public Dictionary<string, object> Parameters { get; set; } = new();
    public TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(5);
    public int MaxRetries { get; set; } = 1;
    public bool ContinueOnError { get; set; }
    public string? ErrorHandler { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class WorkflowValidationRule
{
    public string Type { get; set; } = string.Empty; // required, format, range, custom
    public string Field { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, object> Parameters { get; set; } = new();
}

public class WorkflowValidationResult
{
    public bool IsValid { get; set; }
    public List<WorkflowValidationError> Errors { get; set; } = new();
    public List<WorkflowValidationWarning> Warnings { get; set; } = new();
    public DateTime ValidatedAt { get; set; }
    public Guid ValidatedBy { get; set; }
    public string? Notes { get; set; }
}

public class WorkflowValidationError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? NodeId { get; set; }
    public string? ConnectionId { get; set; }
    public string? Field { get; set; }
    public string Severity { get; set; } = string.Empty; // error, warning, info
}

public class WorkflowValidationWarning
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? NodeId { get; set; }
    public string? ConnectionId { get; set; }
    public string? Field { get; set; }
    public string Severity { get; set; } = string.Empty; // error, warning, info
}

public class WorkflowTag
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class Position
{
    public double X { get; set; }
    public double Y { get; set; }
}

public class Size
{
    public double Width { get; set; }
    public double Height { get; set; }
}

public enum WorkflowStatus
{
    Draft,
    Active,
    Inactive,
    Archived,
    Deleted
}

public enum WorkflowConnectionType
{
    Success,
    Failure,
    Conditional,
    Parallel,
    Sequential
}

// Workflow Execution Entities
public class WorkflowExecution : BaseEntity
{
    public Guid WorkflowId { get; set; }
    public Workflow Workflow { get; set; } = null!;
    public Guid WorkflowVersionId { get; set; }
    public Guid StartedBy { get; set; }
    public User User { get; set; } = null!;
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public WorkflowExecutionStatus Status { get; set; }
    public Dictionary<string, object> Inputs { get; set; } = new();
    public Dictionary<string, object> Outputs { get; set; } = new();
    public List<WorkflowExecutionStep> Steps { get; set; } = new();
    public List<WorkflowExecutionError> Errors { get; set; } = new();
    public TimeSpan TotalExecutionTime { get; set; }
    public double TotalCost { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
    
    // Additional properties expected by Infrastructure
    public Guid UserId { get; set; }
    public Guid? CancelledBy { get; set; }
    public Guid? ConversationId { get; set; }
    public ExecutionType ExecutionType { get; set; }
    public int Priority { get; set; }
    public DateTime? CancelledAt { get; set; }
    public User? CancelledByUser { get; set; }
    public DateTime? TimeoutAt { get; set; }
    public TimeSpan? EstimatedDuration { get; set; }
    public TimeSpan? ActualDuration { get; set; }
    public double Progress { get; set; }
    public int StepCount { get; set; }
    public int CompletedSteps { get; set; }
    public int FailedSteps { get; set; }
    public int SkippedSteps { get; set; }
    public int TotalTokens { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ErrorCode { get; set; }
    public Conversation? Conversation { get; set; }
}

public enum ExecutionType
{
    Manual,
    Scheduled,
    Webhook,
    Event,
    API
}

public class WorkflowExecutionStep
{
    public Guid Id { get; set; }
    public Guid ExecutionId { get; set; }
    public string NodeId { get; set; } = string.Empty;
    public string NodeName { get; set; } = string.Empty;
    public string NodeType { get; set; } = string.Empty;
    public WorkflowExecutionStepStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public TimeSpan ExecutionTime { get; set; }
    public double Cost { get; set; }
    public Dictionary<string, object> Inputs { get; set; } = new();
    public object? Output { get; set; }
    public List<string> Errors { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class WorkflowExecutionError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? NodeId { get; set; }
    public string? StepId { get; set; }
    public DateTime OccurredAt { get; set; }
    public string Severity { get; set; } = string.Empty;
    public Dictionary<string, object> Context { get; set; } = new();
}

public enum WorkflowExecutionStatus
{
    Pending,
    Running,
    Paused,
    Completed,
    Failed,
    Cancelled,
    WaitingForHumanInput
}

public enum WorkflowExecutionStepStatus
{
    Pending,
    Running,
    Completed,
    Failed,
    Skipped,
    WaitingForHumanInput
}
