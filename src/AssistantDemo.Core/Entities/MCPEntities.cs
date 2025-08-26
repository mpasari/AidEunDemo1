using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class MCPTool : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public MCPToolStatus Status { get; set; }
    public MCPToolType Type { get; set; }
    public MCPToolConfiguration Configuration { get; set; } = new();
    public List<MCPToolFunction> Functions { get; set; } = new();
    public List<MCPToolResource> Resources { get; set; } = new();
    public List<MCPToolTag> Tags { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
    public bool IsPublic { get; set; }
    public bool IsActive { get; set; }
    public string? ParentToolId { get; set; }
    public List<string> SupportedUseCases { get; set; } = new();
    public List<string> SupportedFormats { get; set; } = new();
    public List<string> SupportedLanguages { get; set; } = new();
    public int ExecutionCount { get; set; }
    public double AverageExecutionTime { get; set; }
    public double SuccessRate { get; set; }
    public DateTime? LastExecuted { get; set; }
    public string? Version { get; set; }
    public string? Author { get; set; }
    public string? License { get; set; }
    
    // Additional properties expected by Infrastructure
    public string ServerUrl { get; set; } = string.Empty;
    public int ServerPort { get; set; }
    public string AuthenticationType { get; set; } = string.Empty;
    public string AuthenticationConfig { get; set; } = string.Empty;
    public string Capabilities { get; set; } = string.Empty;
    public string HealthStatus { get; set; } = string.Empty;
    public DateTime? LastHealthCheck { get; set; }
    public int UsageCount { get; set; }
    public double AverageResponseTime { get; set; }
    public List<ToolPermission> Permissions { get; set; } = new();
}

public class MCPToolConfiguration
{
    public string ConnectionType { get; set; } = string.Empty; // tcp, unix, stdio, etc.
    public string ConnectionString { get; set; } = string.Empty;
    public Dictionary<string, object> ConnectionParameters { get; set; } = new();
    public MCPAuthentication Authentication { get; set; } = new();
    public MCPToolSettings Settings { get; set; } = new();
    public List<MCPToolEnvironment> Environments { get; set; } = new();
    public Dictionary<string, object> AdvancedSettings { get; set; } = new();
}

public class MCPAuthentication
{
    public string Type { get; set; } = string.Empty; // none, basic, oauth, api_key, custom
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? ApiKey { get; set; }
    public string? OAuthConfig { get; set; }
    public Dictionary<string, object> CustomAuth { get; set; } = new();
    public bool IsEncrypted { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

public class MCPToolSettings
{
    public TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(5);
    public int MaxRetries { get; set; } = 3;
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);
    public bool EnableLogging { get; set; } = true;
    public bool EnableMetrics { get; set; } = true;
    public bool EnableCaching { get; set; } = true;
    public TimeSpan CacheTTL { get; set; } = TimeSpan.FromMinutes(30);
    public int MaxConcurrentExecutions { get; set; } = 10;
    public Dictionary<string, object> PerformanceSettings { get; set; } = new();
    public Dictionary<string, object> SecuritySettings { get; set; } = new();
}

public class MCPToolEnvironment
{
    public string Name { get; set; } = string.Empty; // development, staging, production
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public Dictionary<string, string> EnvironmentVariables { get; set; } = new();
    public Dictionary<string, object> Configuration { get; set; } = new();
    public string? ConnectionString { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class MCPToolFunction : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<MCPToolParameter> Parameters { get; set; } = new();
    public MCPToolParameter? ReturnValue { get; set; }
    public List<string> RequiredPermissions { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
    public bool IsDeprecated { get; set; }
    public string? DeprecationMessage { get; set; }
    public DateTime? DeprecatedAt { get; set; }
    public int ExecutionCount { get; set; }
    public double AverageExecutionTime { get; set; }
    public double SuccessRate { get; set; }
    
    // Additional properties expected by Infrastructure
    public string ReturnType { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public int UsageCount { get; set; }
    public double AverageResponseTime { get; set; }
    public string Tags { get; set; } = string.Empty;
}

public class MCPToolParameter
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // string, number, boolean, object, array, etc.
    public string Description { get; set; } = string.Empty;
    public bool Required { get; set; }
    public object? DefaultValue { get; set; }
    public List<string> AllowedValues { get; set; } = new();
    public Dictionary<string, object> Validation { get; set; } = new();
    public string? Pattern { get; set; }
    public int? MinLength { get; set; }
    public int? MaxLength { get; set; }
    public double? Minimum { get; set; }
    public double? Maximum { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class MCPToolResource
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // file, directory, url, etc.
    public string Description { get; set; } = string.Empty;
    public string? Path { get; set; }
    public string? Url { get; set; }
    public long? Size { get; set; }
    public string? MimeType { get; set; }
    public Dictionary<string, object> Properties { get; set; } = new();
    public bool IsReadOnly { get; set; }
    public List<string> RequiredPermissions { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class MCPToolTag
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
}

public class MCPToolExecution
{
    public Guid Id { get; set; }
    public Guid MCPToolId { get; set; }
    public string FunctionName { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public Guid ExecutedBy { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public MCPToolExecutionStatus Status { get; set; }
    public Dictionary<string, object> InputParameters { get; set; } = new();
    public object? Output { get; set; }
    public TimeSpan ExecutionTime { get; set; }
    public double Cost { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public Dictionary<string, object> ExecutionMetrics { get; set; } = new();
    public string? Context { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class MCPToolExecutionLog
{
    public Guid Id { get; set; }
    public Guid ExecutionId { get; set; }
    public string Level { get; set; } = string.Empty; // info, warning, error, debug
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? Source { get; set; }
    public Dictionary<string, object> Context { get; set; } = new();
    public string? StackTrace { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class MCPToolPerformance
{
    public Guid Id { get; set; }
    public Guid MCPToolId { get; set; }
    public string MetricName { get; set; } = string.Empty;
    public double Value { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime MeasuredAt { get; set; }
    public string? Context { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class MCPToolHealth
{
    public Guid Id { get; set; }
    public Guid MCPToolId { get; set; }
    public string Status { get; set; } = string.Empty; // healthy, degraded, unhealthy, unknown
    public DateTime CheckedAt { get; set; }
    public TimeSpan ResponseTime { get; set; }
    public string? Message { get; set; }
    public List<string> Issues { get; set; } = new();
    public Dictionary<string, object> Metrics { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class MCPToolPermission
{
    public Guid Id { get; set; }
    public Guid MCPToolId { get; set; }
    public Guid UserId { get; set; }
    public string TenantCode { get; set; } = string.Empty;
    public List<string> Permissions { get; set; } = new(); // read, execute, admin, etc.
    public DateTime GrantedAt { get; set; }
    public Guid GrantedBy { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class MCPToolAudit
{
    public Guid Id { get; set; }
    public Guid MCPToolId { get; set; }
    public string Action { get; set; } = string.Empty; // create, read, update, delete, execute, etc.
    public string TenantCode { get; set; } = string.Empty;
    public Guid PerformedBy { get; set; }
    public DateTime PerformedAt { get; set; }
    public string? ResourceId { get; set; }
    public string? ResourceType { get; set; }
    public Dictionary<string, object> Details { get; set; } = new();
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
}

// MCP Protocol Entities
public class MCPMessage
{
    public string Type { get; set; } = string.Empty; // request, response, notification
    public string Method { get; set; } = string.Empty; // tools/list, tools/call, etc.
    public Dictionary<string, object> Params { get; set; } = new();
    public string? Id { get; set; }
    public object? Result { get; set; }
    public MCPError? Error { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class MCPError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class MCPToolCall
{
    public string Name { get; set; } = string.Empty;
    public Dictionary<string, object> Arguments { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class MCPToolResult
{
    public string Content { get; set; } = string.Empty;
    public List<MCPToolCall> ToolCalls { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public enum MCPToolStatus
{
    Active,
    Inactive,
    Maintenance,
    Deprecated,
    Archived,
    Deleted
}

public enum MCPToolType
{
    General,
    FileSystem,
    Database,
    Network,
    AI,
    Custom
}

public enum MCPToolExecutionStatus
{
    Pending,
    Running,
    Completed,
    Failed,
    Cancelled,
    Timeout
}

// MCP Server Entities
public class MCPServer
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public MCPServerStatus Status { get; set; }
    public MCPServerConfiguration Configuration { get; set; } = new();
    public List<MCPTool> Tools { get; set; } = new();
    public List<MCPServerTag> Tags { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
    public bool IsActive { get; set; }
    public string? Version { get; set; }
    public string? Author { get; set; }
    public DateTime? LastStarted { get; set; }
    public DateTime? LastStopped { get; set; }
    public int RestartCount { get; set; }
}

public class MCPServerConfiguration
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Protocol { get; set; } = string.Empty; // tcp, unix, stdio
    public string? UnixSocketPath { get; set; }
    public bool EnableSSL { get; set; }
    public string? SSLCertificatePath { get; set; }
    public string? SSLKeyPath { get; set; }
    public TimeSpan ConnectionTimeout { get; set; } = TimeSpan.FromSeconds(30);
    public int MaxConnections { get; set; } = 100;
    public bool EnableLogging { get; set; } = true;
    public string LogLevel { get; set; } = "Information";
    public Dictionary<string, object> AdvancedSettings { get; set; } = new();
}

public class MCPServerTag
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public enum MCPServerStatus
{
    Stopped,
    Starting,
    Running,
    Stopping,
    Error,
    Maintenance
}
