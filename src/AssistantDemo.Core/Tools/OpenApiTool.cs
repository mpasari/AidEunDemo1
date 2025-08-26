using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.Core.Tools;

public class OpenApiTool : BaseTool
{
    private readonly List<IToolFunction> _functions = new();
    private readonly string _openApiSpec;
    
    public override IEnumerable<IToolFunction> Functions => _functions.AsReadOnly();
    public override IEnumerable<string> SupportedFormats => new[] { "json", "xml" };
    public override Dictionary<string, object> Configuration { get; } = new();
    
    public OpenApiTool(
        Guid id,
        string name,
        string description,
        string version,
        Guid tenantId,
        string openApiSpec,
        bool isActive = true,
        bool isPublic = false) 
        : base(id, name, description, version, "OpenAPI", tenantId, isActive, isPublic)
    {
        _openApiSpec = openApiSpec;
        Configuration["openApiSpec"] = openApiSpec;
        Configuration["importedAt"] = DateTime.UtcNow;
    }
    
    public void AddFunction(IToolFunction function)
    {
        _functions.Add(function);
        UpdateLastModified();
    }
    
    public void SetName(string name)
    {
        Name = name;
        UpdateLastModified();
    }
    
    public void SetDescription(string description)
    {
        Description = description;
        UpdateLastModified();
    }
    
    public void SetVersion(string version)
    {
        Version = version;
        UpdateLastModified();
    }
    
    protected override async Task<IToolResult> ExecuteFunctionAsync(IToolFunction function, Dictionary<string, object> parameters, CancellationToken cancellationToken)
    {
        // This is a placeholder implementation
        // In a real implementation, this would make HTTP requests to the actual API
        // based on the OpenAPI specification
        
        try
        {
            // Simulate API call
            await Task.Delay(100, cancellationToken); // Simulate network delay
            
            return new ToolResult
            {
                IsSuccess = true,
                Data = $"Executed {function.Name} with parameters: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value}"))}",
                ContentType = "text/plain",
                TokenUsage = 0,
                Cost = 0.0m
            };
        }
        catch (Exception ex)
        {
            return new ToolResult
            {
                IsSuccess = false,
                ErrorMessage = $"Failed to execute {function.Name}: {ex.Message}",
                Exception = ex
            };
        }
    }
}
