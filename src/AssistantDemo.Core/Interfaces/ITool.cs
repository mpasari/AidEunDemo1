namespace AssistantDemo.Core.Interfaces;

public interface ITool
{
    Guid Id { get; }
    string Name { get; }
    string Description { get; }
    string Version { get; }
    string Type { get; } // MCP, API, Custom, etc.
    bool IsActive { get; }
    bool IsPublic { get; }
    Guid TenantId { get; }
    DateTime CreatedAt { get; }
    DateTime UpdatedAt { get; }
    
    // Tool capabilities
    IEnumerable<IToolFunction> Functions { get; }
    IEnumerable<string> SupportedFormats { get; }
    Dictionary<string, object> Configuration { get; }
    
    // Tool execution
    Task<bool> CanExecuteAsync(string functionName, CancellationToken cancellationToken = default);
    Task<IToolResult> ExecuteAsync(string functionName, Dictionary<string, object> parameters, CancellationToken cancellationToken = default);
    
    // Tool health and status
    Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default);
    Task<IToolStatus> GetStatusAsync(CancellationToken cancellationToken = default);
}
