namespace AssistantDemo.Core.Interfaces;

public interface IMcpTool : ITool
{
    // MCP-specific properties
    string McpVersion { get; }
    string ServerName { get; }
    string ServerVersion { get; }
    string ServerDescription { get; }
    
    // MCP server connection
    string ServerUrl { get; }
    McpAuthenticationType AuthenticationType { get; }
    Dictionary<string, object> AuthenticationConfig { get; }
    
    // MCP capabilities
    IEnumerable<string> SupportedResources { get; }
    IEnumerable<string> SupportedTools { get; }
    bool SupportsStreaming { get; }
    bool SupportsNotifications { get; }
    
    // MCP server management
    Task<bool> ConnectAsync(CancellationToken cancellationToken = default);
    Task<bool> DisconnectAsync(CancellationToken cancellationToken = default);
    Task<bool> IsConnectedAsync(CancellationToken cancellationToken = default);
    
    // MCP resource operations
    Task<IEnumerable<McpResource>> ListResourcesAsync(string resourceType, CancellationToken cancellationToken = default);
    Task<McpResource?> GetResourceAsync(string resourceType, string resourceId, CancellationToken cancellationToken = default);
    Task<McpResource?> CreateResourceAsync(string resourceType, Dictionary<string, object> properties, CancellationToken cancellationToken = default);
    Task<bool> UpdateResourceAsync(string resourceType, string resourceId, Dictionary<string, object> properties, CancellationToken cancellationToken = default);
    Task<bool> DeleteResourceAsync(string resourceType, string resourceId, CancellationToken cancellationToken = default);
    
    // MCP tool operations
    Task<IEnumerable<McpTool>> ListToolsAsync(CancellationToken cancellationToken = default);
    Task<McpTool?> GetToolAsync(string toolName, CancellationToken cancellationToken = default);
    Task<McpToolResult> CallToolAsync(string toolName, Dictionary<string, object> arguments, CancellationToken cancellationToken = default);
}

public enum McpAuthenticationType
{
    None,
    Basic,
    Bearer,
    ApiKey,
    OAuth2,
    Custom
}

public interface McpResource
{
    string Id { get; }
    string Type { get; }
    string Name { get; }
    string Description { get; }
    Dictionary<string, object> Properties { get; }
    DateTime CreatedAt { get; }
    DateTime UpdatedAt { get; }
}

public interface McpTool
{
    string Name { get; }
    string Description { get; }
    IEnumerable<McpParameter> Parameters { get; }
    McpParameter? ReturnType { get; }
    Dictionary<string, object> Metadata { get; }
}

public interface McpParameter
{
    string Name { get; }
    string Type { get; }
    string Description { get; }
    bool IsRequired { get; }
    object? DefaultValue { get; }
    Dictionary<string, object> Constraints { get; }
}

public interface McpToolResult
{
    bool IsSuccess { get; }
    object? Data { get; }
    string? ErrorMessage { get; }
    Dictionary<string, object> Metadata { get; }
}
