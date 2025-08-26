using AssistantDemo.Core.Entities;

namespace AssistantDemo.Tools.Interfaces;

public interface IMCPService
{
    Task<MCPTool> CreateToolAsync(CreateMCPToolRequest request, string tenantCode, Guid userId);
    Task<MCPTool?> GetToolAsync(Guid toolId, string tenantCode);
    Task<List<MCPTool>> GetToolsAsync(string tenantCode, Guid userId, MCPToolFilter filter);
    Task<MCPTool> UpdateToolAsync(Guid toolId, UpdateMCPToolRequest request, string tenantCode, Guid userId);
    Task<bool> DeleteToolAsync(Guid toolId, string tenantCode, Guid userId);
    Task<MCPServer> CreateServerAsync(CreateMCPServerRequest request, string tenantCode, Guid userId);
    Task<MCPServer?> GetServerAsync(Guid serverId, string tenantCode);
    Task<List<MCPServer>> GetServersAsync(string tenantCode, Guid userId);
    Task<MCPServer> UpdateServerAsync(Guid serverId, UpdateMCPServerRequest request, string tenantCode, Guid userId);
    Task<bool> DeleteServerAsync(Guid serverId, string tenantCode, Guid userId);
    Task<bool> StartServerAsync(Guid serverId, string tenantCode, Guid userId);
    Task<bool> StopServerAsync(Guid serverId, string tenantCode, Guid userId);
    Task<MCPToolHealth> GetToolHealthAsync(Guid toolId, string tenantCode);
    Task<MCPToolExecution> ExecuteToolAsync(Guid toolId, string functionName, Dictionary<string, object> parameters, string tenantCode, Guid userId);
    Task<MCPToolExecution?> GetExecutionAsync(Guid executionId, string tenantCode);
    Task<List<MCPToolExecution>> GetExecutionHistoryAsync(Guid toolId, string tenantCode, Guid userId, int limit = 100);
    Task<List<MCPToolFunction>> GetToolFunctionsAsync(Guid toolId, string tenantCode);
    Task<MCPToolFunction?> GetToolFunctionAsync(Guid toolId, string functionName, string tenantCode);
    Task<MCPToolPermission> GetToolPermissionAsync(Guid toolId, Guid userId, string tenantCode);
    Task<bool> GrantToolPermissionAsync(Guid toolId, Guid userId, List<string> permissions, string tenantCode, Guid grantedBy);
    Task<bool> RevokeToolPermissionAsync(Guid toolId, Guid userId, string tenantCode, Guid revokedBy);
    Task<MCPMessage> SendMessageAsync(Guid toolId, MCPMessage message, string tenantCode);
    Task<MCPToolResult> ProcessToolCallAsync(MCPToolCall toolCall, string tenantCode, Guid userId);
    Task<List<MCPTool>> DiscoverToolsAsync(string tenantCode, Guid userId);
    Task<bool> TestToolConnectionAsync(Guid toolId, string tenantCode);
    Task<MCPToolPerformance> GetToolPerformanceAsync(Guid toolId, string metricName, DateTime from, DateTime to, string tenantCode);
}

public record CreateMCPToolRequest
{
    public string Name { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public MCPToolType Type { get; init; }
    public MCPToolConfiguration Configuration { get; init; } = new();
    public List<MCPToolFunction> Functions { get; init; } = new();
    public List<MCPToolResource> Resources { get; init; } = new();
    public List<string> Tags { get; init; } = new();
    public bool IsPublic { get; init; } = false;
    public string? ParentToolId { get; init; }
    public List<string> SupportedUseCases { get; init; } = new();
    public List<string> SupportedFormats { get; init; } = new();
    public List<string> SupportedLanguages { get; init; } = new();
    public string? Version { get; init; }
    public string? Author { get; init; }
    public string? License { get; init; }
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record UpdateMCPToolRequest
{
    public string? Name { get; init; }
    public string? DisplayName { get; init; }
    public string? Description { get; init; }
    public MCPToolConfiguration? Configuration { get; init; }
    public List<MCPToolFunction>? Functions { get; init; }
    public List<MCPToolResource>? Resources { get; init; }
    public List<string>? Tags { get; init; }
    public bool? IsPublic { get; init; }
    public List<string>? SupportedUseCases { get; init; }
    public List<string>? SupportedFormats { get; init; }
    public List<string>? SupportedLanguages { get; init; }
    public string? Version { get; init; }
    public string? Author { get; init; }
    public string? License { get; init; }
    public Dictionary<string, object>? Metadata { get; init; }
}

public record CreateMCPServerRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public MCPServerConfiguration Configuration { get; init; } = new();
    public List<string> Tags { get; init; } = new();
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record UpdateMCPServerRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public MCPServerConfiguration? Configuration { get; init; }
    public List<string>? Tags { get; init; }
    public Dictionary<string, object>? Metadata { get; init; }
}

public record MCPToolFilter
{
    public string? Name { get; init; }
    public MCPToolType? Type { get; init; }
    public List<string>? Tags { get; init; }
    public MCPToolStatus? Status { get; init; }
    public bool? IsPublic { get; init; }
    public List<string>? SupportedUseCases { get; init; }
    public List<string>? SupportedFormats { get; init; }
    public DateTime? CreatedFrom { get; init; }
    public DateTime? CreatedTo { get; init; }
    public int Skip { get; init; } = 0;
    public int Take { get; init; } = 50;
    public string SortBy { get; init; } = "CreatedAt";
    public string SortOrder { get; init; } = "desc";
}

public record MCPToolExecutionRequest
{
    public string FunctionName { get; init; } = string.Empty;
    public Dictionary<string, object> Parameters { get; init; } = new();
    public TimeSpan? Timeout { get; init; }
    public bool EnableLogging { get; init; } = true;
    public Dictionary<string, object> Metadata { get; init; } = new();
}
