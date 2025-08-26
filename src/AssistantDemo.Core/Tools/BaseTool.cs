using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.Core.Tools;

public abstract class BaseTool : ITool
{
    public Guid Id { get; protected set; }
    public string Name { get; protected set; }
    public string Description { get; protected set; }
    public string Version { get; protected set; }
    public string Type { get; protected set; }
    public bool IsActive { get; protected set; }
    public bool IsPublic { get; protected set; }
    public Guid TenantId { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime UpdatedAt { get; protected set; }
    
    public abstract IEnumerable<IToolFunction> Functions { get; }
    public abstract IEnumerable<string> SupportedFormats { get; }
    public abstract Dictionary<string, object> Configuration { get; }
    
    protected BaseTool(
        Guid id,
        string name,
        string description,
        string version,
        string type,
        Guid tenantId,
        bool isActive = true,
        bool isPublic = false)
    {
        Id = id;
        Name = name;
        Description = description;
        Version = version;
        Type = type;
        TenantId = tenantId;
        IsActive = isActive;
        IsPublic = isPublic;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public virtual async Task<bool> CanExecuteAsync(string functionName, CancellationToken cancellationToken = default)
    {
        if (!IsActive)
            return false;
            
        return Functions.Any(f => f.Name.Equals(functionName, StringComparison.OrdinalIgnoreCase) && f.IsActive);
    }
    
    public virtual async Task<IToolResult> ExecuteAsync(string functionName, Dictionary<string, object> parameters, CancellationToken cancellationToken = default)
    {
        if (!await CanExecuteAsync(functionName, cancellationToken))
        {
            return new ToolResult
            {
                IsSuccess = false,
                ErrorMessage = $"Function '{functionName}' is not available or not active"
            };
        }
        
        try
        {
            var function = Functions.FirstOrDefault(f => f.Name.Equals(functionName, StringComparison.OrdinalIgnoreCase));
            if (function == null)
            {
                return new ToolResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"Function '{functionName}' not found"
                };
            }
            
            // Validate parameters
            if (!await function.ValidateParametersAsync(parameters, cancellationToken))
            {
                return new ToolResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Invalid parameters provided"
                };
            }
            
            var startTime = DateTime.UtcNow;
            var result = await ExecuteFunctionAsync(function, parameters, cancellationToken);
            var executionTime = DateTime.UtcNow - startTime;
            
            // Update result metadata
            if (result is ToolResult toolResult)
            {
                toolResult.ExecutedAt = startTime;
                toolResult.ExecutionTime = executionTime;
            }
            
            return result;
        }
        catch (Exception ex)
        {
            return new ToolResult
            {
                IsSuccess = false,
                ErrorMessage = ex.Message,
                Exception = ex
            };
        }
    }
    
    public virtual async Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var status = await GetStatusAsync(cancellationToken);
            return status?.IsHealthy ?? false;
        }
        catch
        {
            return false;
        }
    }
    
    public virtual async Task<IToolStatus> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        return new ToolStatus
        {
            IsHealthy = IsActive,
            Status = IsActive ? "Healthy" : "Inactive",
            LastChecked = DateTime.UtcNow,
            LastHealthy = IsActive ? DateTime.UtcNow : DateTime.MinValue,
            AverageResponseTime = TimeSpan.Zero,
            SuccessCount = 0,
            ErrorCount = 0,
            SuccessRate = 1.0m,
            ActiveConnections = 0,
            QueuedRequests = 0,
            CpuUsage = 0,
            MemoryUsage = 0,
            Metrics = new Dictionary<string, object>(),
            Warnings = Enumerable.Empty<string>()
        };
    }
    
    protected abstract Task<IToolResult> ExecuteFunctionAsync(IToolFunction function, Dictionary<string, object> parameters, CancellationToken cancellationToken);
    
    protected void UpdateLastModified()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
