# Milestone 8: Tool Integration

## Overview
Milestone 8 implements the foundation for tool integration in the Enterprise AI Assistant, including MCP tool implementations, API tool management, Swagger/OpenAPI specification import, and the tool marketplace foundation. This milestone establishes the infrastructure for discovering, importing, and managing various types of tools that can be used by the AI system.

## Objectives
- Implement comprehensive tool management interfaces and base classes
- Create OpenAPI/Swagger specification import functionality
- Establish MCP (Model Context Protocol) tool integration framework
- Build tool marketplace foundation for discovery and distribution
- Provide tool validation and parameter management capabilities
- Ensure extensible architecture for future tool types

## Architecture

### Tool Management System
The tool management system provides a unified interface for different types of tools, allowing the AI system to discover, validate, and execute tools dynamically.

#### Core Tool Interface (`ITool`)
```csharp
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
```

#### Tool Function Interface (`IToolFunction`)
```csharp
public interface IToolFunction
{
    Guid Id { get; }
    string Name { get; }
    string Description { get; }
    string Category { get; }
    bool IsActive { get; }
    
    // Function parameters
    IEnumerable<IToolParameter> Parameters { get; }
    IToolParameter? ReturnType { get; }
    
    // Function metadata
    string? Example { get; }
    string? Documentation { get; }
    Dictionary<string, object> Metadata { get; }
    
    // Function capabilities
    bool RequiresAuthentication { get; }
    bool IsAsync { get; }
    TimeSpan? Timeout { get; }
    
    // Function validation
    Task<bool> ValidateParametersAsync(Dictionary<string, object> parameters, CancellationToken cancellationToken = default);
    Task<IToolParameterValidationResult> ValidateParameterAsync(string parameterName, object value, CancellationToken cancellationToken = default);
}
```

#### Tool Parameter Interface (`IToolParameter`)
```csharp
public interface IToolParameter
{
    string Name { get; }
    string Description { get; }
    string Type { get; } // string, int, bool, object, array, etc.
    bool IsRequired { get; }
    object? DefaultValue { get; }
    
    // Parameter constraints
    string? Pattern { get; } // Regex pattern for validation
    object? Minimum { get; }
    object? Maximum { get; }
    int? MinLength { get; }
    int? MaxLength { get; }
    IEnumerable<object>? AllowedValues { get; }
    
    // Parameter metadata
    string? Format { get; } // date, email, uri, etc.
    string? Example { get; }
    Dictionary<string, object> Metadata { get; }
    
    // Parameter validation
    Task<bool> IsValidAsync(object value, CancellationToken cancellationToken = default);
    Task<string?> GetValidationErrorAsync(object value, CancellationToken cancellationToken = default);
}
```

### OpenAPI/Swagger Integration
The OpenAPI integration system allows users to import API specifications and automatically create tool definitions with full parameter validation.

#### OpenAPI Importer (`IOpenApiImporter`)
```csharp
public interface IOpenApiImporter
{
    // OpenAPI specification import
    Task<ITool> ImportFromUrlAsync(string url, Guid tenantId, CancellationToken cancellationToken = default);
    Task<ITool> ImportFromFileAsync(string filePath, Guid tenantId, CancellationToken cancellationToken = default);
    Task<ITool> ImportFromContentAsync(string openApiContent, Guid tenantId, CancellationToken cancellationToken = default);
    
    // Import validation
    Task<bool> ValidateSpecificationAsync(string openApiContent, CancellationToken cancellationToken = default);
    Task<IEnumerable<string>> GetValidationErrorsAsync(string openApiContent, CancellationToken cancellationToken = default);
    
    // Import options and configuration
    Task<ITool> ImportWithOptionsAsync(string openApiContent, OpenApiImportOptions options, CancellationToken cancellationToken = default);
    Task<OpenApiImportPreview> PreviewImportAsync(string openApiContent, OpenApiImportOptions options, CancellationToken cancellationToken = default);
    
    // Import metadata
    Task<OpenApiMetadata> ExtractMetadataAsync(string openApiContent, CancellationToken cancellationToken = default);
    Task<IEnumerable<string>> GetSupportedFormatsAsync(CancellationToken cancellationToken = default);
}
```

#### Import Options and Preview
```csharp
public interface OpenApiImportOptions
{
    string ToolName { get; set; }
    string ToolDescription { get; set; }
    string ToolVersion { get; set; }
    bool IncludeDeprecatedEndpoints { get; set; }
    bool IncludeInternalEndpoints { get; set; }
    IEnumerable<string> ExcludedPaths { get; set; }
    IEnumerable<string> ExcludedOperations { get; set; }
    Dictionary<string, object> DefaultParameters { get; set; }
    Dictionary<string, object> ToolMetadata { get; set; }
}

public interface OpenApiImportPreview
{
    string ToolName { get; }
    string ToolDescription { get; }
    int EndpointCount { get; }
    int FunctionCount { get; }
    IEnumerable<string> Categories { get; }
    IEnumerable<string> Tags { get; }
    Dictionary<string, object> Metadata { get; }
}
```

### MCP (Model Context Protocol) Integration
MCP integration provides a standardized way to connect to external tools and services that implement the Model Context Protocol.

#### MCP Tool Interface (`IMcpTool`)
```csharp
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
```

### Tool Marketplace Foundation
The tool marketplace provides discovery, rating, and distribution capabilities for tools across tenants.

#### Tool Marketplace Interface (`IToolMarketplace`)
```csharp
public interface IToolMarketplace
{
    // Tool discovery
    Task<IEnumerable<ITool>> DiscoverToolsAsync(ToolDiscoveryOptions options, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetTrendingToolsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetNewToolsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetToolsByCategoryAsync(string category, CancellationToken cancellationToken = default);
    
    // Tool search and filtering
    Task<IEnumerable<ITool>> SearchToolsAsync(string searchTerm, ToolSearchOptions options, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetToolsByTagsAsync(IEnumerable<string> tags, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetToolsByRatingAsync(int minRating, CancellationToken cancellationToken = default);
    
    // Tool interaction
    Task<bool> InstallToolAsync(Guid toolId, Guid tenantId, CancellationToken cancellationToken = default);
    Task<bool> UninstallToolAsync(Guid toolId, Guid tenantId, CancellationToken cancellationToken = default);
    Task<bool> RateToolAsync(Guid toolId, Guid userId, int rating, string? comment, CancellationToken cancellationToken = default);
    Task<bool> FavoriteToolAsync(Guid toolId, Guid userId, CancellationToken cancellationToken = default);
    
    // User preferences
    Task<IEnumerable<ITool>> GetFavoriteToolsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetInstalledToolsAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetRecommendedToolsAsync(Guid userId, CancellationToken cancellationToken = default);
}
```

## Implementation Details

### Base Tool Implementation
The `BaseTool` class provides common functionality for all tools:

```csharp
public abstract class BaseTool : ITool
{
    // Common properties and methods
    public virtual async Task<bool> CanExecuteAsync(string functionName, CancellationToken cancellationToken = default)
    {
        if (!IsActive)
            return false;
            
        return Functions.Any(f => f.Name.Equals(functionName, StringComparison.OrdinalIgnoreCase) && f.IsActive);
    }
    
    public virtual async Task<IToolResult> ExecuteAsync(string functionName, Dictionary<string, object> parameters, CancellationToken cancellationToken = default)
    {
        // Common execution logic
        // Parameter validation
        // Function execution
        // Result handling
    }
    
    protected abstract Task<IToolResult> ExecuteFunctionAsync(IToolFunction function, Dictionary<string, object> parameters, CancellationToken cancellationToken = default);
}
```

### OpenAPI Tool Implementation
The `OpenApiTool` class represents API tools imported from OpenAPI specifications:

```csharp
public class OpenApiTool : BaseTool
{
    private readonly List<IToolFunction> _functions = new();
    private readonly string _openApiSpec;
    
    public override IEnumerable<IToolFunction> Functions => _functions.AsReadOnly();
    public override IEnumerable<string> SupportedFormats => new[] { "json", "xml" };
    public override Dictionary<string, object> Configuration { get; } = new();
    
    public void AddFunction(IToolFunction function)
    {
        _functions.Add(function);
        UpdateLastModified();
    }
    
    protected override async Task<IToolResult> ExecuteFunctionAsync(IToolFunction function, Dictionary<string, object> parameters, CancellationToken cancellationToken)
    {
        // Make HTTP requests to the actual API based on OpenAPI specification
        // Handle authentication, parameter mapping, and response processing
    }
}
```

### Parameter Validation System
The parameter validation system ensures that tool parameters meet their defined constraints:

```csharp
public class OpenApiToolParameter : IToolParameter
{
    public async Task<bool> IsValidAsync(object value, CancellationToken cancellationToken = default)
    {
        if (value == null)
            return !IsRequired;
        
        try
        {
            // Type validation
            if (!IsTypeValid(value))
                return false;
            
            // Pattern validation
            if (!string.IsNullOrEmpty(Pattern) && value is string stringValue)
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(stringValue, Pattern))
                    return false;
            }
            
            // Length validation
            if (value is string strValue)
            {
                if (MinLength.HasValue && strValue.Length < MinLength.Value)
                    return false;
                    
                if (MaxLength.HasValue && strValue.Length > MaxLength.Value)
                    return false;
            }
            
            // Numeric validation
            if (value is IComparable comparable)
            {
                if (Minimum != null && comparable.CompareTo(Minimum) < 0)
                    return false;
                    
                if (Maximum != null && comparable.CompareTo(Maximum) > 0)
                    return false;
            }
            
            // Allowed values validation
            if (AllowedValues != null && !AllowedValues.Contains(value))
                return false;
            
            return true;
        }
        catch
        {
            return false;
        }
    }
}
```

### OpenAPI Specification Parsing
The OpenAPI importer parses specifications and creates tool definitions:

```csharp
public class OpenApiImporter : IOpenApiImporter
{
    public async Task<ITool> ImportFromContentAsync(string openApiContent, Guid tenantId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Parse OpenAPI specification
            var openApiDoc = JsonSerializer.Deserialize<JsonElement>(openApiContent);
            
            // Extract basic information
            var info = openApiDoc.GetProperty("info");
            var title = info.GetProperty("title").GetString() ?? "Imported API Tool";
            var description = info.GetProperty("description").GetString() ?? "Tool imported from OpenAPI specification";
            var version = info.GetProperty("version").GetString() ?? "1.0.0";
            
            // Create tool
            var tool = new OpenApiTool(
                Guid.NewGuid(),
                title,
                description,
                version,
                tenantId,
                openApiContent
            );
            
            // Parse paths and operations
            if (openApiDoc.TryGetProperty("paths", out var paths))
            {
                await ParsePathsAsync(tool, paths, cancellationToken);
            }
            
            return tool;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to import OpenAPI specification content");
            throw new InvalidOperationException("Failed to import OpenAPI specification content", ex);
        }
    }
    
    private async Task ParsePathsAsync(OpenApiTool tool, JsonElement paths, CancellationToken cancellationToken)
    {
        foreach (var path in paths.EnumerateObject())
        {
            var pathValue = path.Value;
            
            foreach (var operation in pathValue.EnumerateObject())
            {
                var httpMethod = operation.Name;
                var operationObj = operation.Value;
                
                if (operationObj.TryGetProperty("operationId", out var operationId))
                {
                    var functionName = operationId.GetString();
                    var summary = operationObj.TryGetProperty("summary", out var summaryProp) ? summaryProp.GetString() : "";
                    
                    // Parse parameters and create function
                    var parameters = await ParseParametersAsync(operationObj, cancellationToken);
                    var function = new OpenApiToolFunction(/* ... */);
                    
                    tool.AddFunction(function);
                }
            }
        }
    }
}
```

## Testing

### Unit Tests
Comprehensive unit tests for all tool components:

#### OpenAPI Importer Tests
```csharp
[Fact]
public async Task ImportFromContentAsync_ValidOpenApiSpec_CreatesTool()
{
    // Arrange
    var openApiSpec = GetValidOpenApiSpec();
    var tenantId = Guid.NewGuid();
    
    // Act
    var tool = await _importer.ImportFromContentAsync(openApiSpec, tenantId);
    
    // Assert
    Assert.NotNull(tool);
    Assert.Equal("Pet Store API", tool.Name);
    Assert.Equal("A sample Pet Store API", tool.Description);
    Assert.Equal("1.0.0", tool.Version);
    Assert.Equal("OpenAPI", tool.Type);
    Assert.Equal(tenantId, tool.TenantId);
    Assert.True(tool.IsActive);
    Assert.False(tool.IsPublic);
}

[Fact]
public async Task ImportFromContentAsync_ValidOpenApiSpec_CreatesFunctions()
{
    // Arrange
    var openApiSpec = GetValidOpenApiSpec();
    var tenantId = Guid.NewGuid();
    
    // Act
    var tool = await _importer.ImportFromContentAsync(openApiSpec, tenantId);
    
    // Assert
    Assert.NotNull(tool);
    var functions = tool.Functions.ToList();
    Assert.Equal(2, functions.Count);
    
    var getPetsFunction = functions.FirstOrDefault(f => f.Name == "getPets");
    Assert.NotNull(getPetsFunction);
    Assert.Equal("GET", getPetsFunction.Category);
    Assert.True(getPetsFunction.IsActive);
}
```

#### Tool Parameter Validation Tests
```csharp
[Fact]
public async Task IsValidAsync_StringParameter_ValidString_ReturnsTrue()
{
    // Arrange
    var parameter = new OpenApiToolParameter("name", "User name", "string", true, null);
    
    // Act
    var isValid = await parameter.IsValidAsync("John Doe");
    
    // Assert
    Assert.True(isValid);
}

[Fact]
public async Task IsValidAsync_StringParameter_WithMinLength_TooShort_ReturnsFalse()
{
    // Arrange
    var parameter = new OpenApiToolParameter("name", "User name", "string", true, null)
    {
        MinLength = 3
    };
    
    // Act
    var isValid = await parameter.IsValidAsync("Jo");
    
    // Assert
    Assert.False(isValid);
}
```

## Usage Examples

### Importing an OpenAPI Specification
```csharp
// Import from URL
var tool = await _openApiImporter.ImportFromUrlAsync(
    "https://petstore.swagger.io/v2/swagger.json", 
    tenantId
);

// Import from file
var tool = await _openApiImporter.ImportFromFileAsync(
    "path/to/api-spec.json", 
    tenantId
);

// Import with custom options
var options = new OpenApiImportOptions
{
    ToolName = "Custom Pet Store",
    ToolDescription = "Custom description",
    TenantId = tenantId,
    ExcludedPaths = new[] { "/internal/*" }
};

var tool = await _openApiImporter.ImportWithOptionsAsync(openApiContent, options);
```

### Using Imported Tools
```csharp
// Check if tool can execute a function
if (await tool.CanExecuteAsync("getPets"))
{
    // Execute the function
    var result = await tool.ExecuteAsync("getPets", new Dictionary<string, object>
    {
        ["limit"] = 10
    });
    
    if (result.IsSuccess)
    {
        var data = result.GetData<string>();
        Console.WriteLine($"API Response: {data}");
    }
}
```

### Tool Parameter Validation
```csharp
// Validate parameters before execution
var parameters = new Dictionary<string, object>
{
    ["email"] = "john@example.com",
    ["age"] = 25
};

var function = tool.Functions.First(f => f.Name == "createUser");
if (await function.ValidateParametersAsync(parameters))
{
    var result = await tool.ExecuteAsync("createUser", parameters);
    // Handle result
}
else
{
    // Handle validation errors
    foreach (var param in function.Parameters)
    {
        var validationResult = await function.ValidateParameterAsync(param.Name, parameters.GetValueOrDefault(param.Name));
        if (!validationResult.IsValid)
        {
            Console.WriteLine($"Parameter {param.Name} is invalid: {validationResult.ErrorMessage}");
        }
    }
}
```

## Benefits

### Extensibility
- **Plugin Architecture**: Easy to add new tool types
- **Interface-Based Design**: Consistent tool behavior across implementations
- **Configuration-Driven**: Tools can be configured without code changes

### Developer Experience
- **OpenAPI Import**: Automatically create tools from existing API specifications
- **Parameter Validation**: Built-in validation with detailed error messages
- **Tool Discovery**: Find and install tools from the marketplace

### Enterprise Features
- **Multi-Tenancy**: Tools are isolated by tenant
- **Access Control**: Granular permissions for tool usage
- **Audit Trail**: Track tool usage and performance

### Performance
- **Async Operations**: Non-blocking tool execution
- **Caching Support**: Ready for Redis integration
- **Health Monitoring**: Track tool availability and performance

## Next Steps

### Immediate Next Steps
1. **Tool Registry Implementation**: Complete the tool registry for tool lifecycle management
2. **MCP Tool Implementation**: Implement concrete MCP tool classes
3. **Tool Marketplace**: Complete the marketplace implementation
4. **Integration Testing**: Test with real OpenAPI specifications

### Future Enhancements
1. **Advanced Validation**: Schema-based parameter validation
2. **Tool Composition**: Combine multiple tools into workflows
3. **Performance Monitoring**: Track tool execution metrics
4. **Tool Versioning**: Support for tool updates and rollbacks
5. **Custom Tool Development**: Framework for building custom tools

## Success Metrics

### Functionality
- **OpenAPI Import**: Successfully import 95%+ of valid OpenAPI specifications
- **Parameter Validation**: 100% parameter validation coverage
- **Tool Execution**: Successful execution of imported tools

### Performance
- **Import Speed**: Import tools in < 5 seconds for typical specifications
- **Validation Speed**: Parameter validation in < 100ms
- **Tool Execution**: Tool execution in < 2 seconds for typical operations

### Quality
- **Test Coverage**: 90%+ test coverage for all tool components
- **Error Handling**: Comprehensive error messages for validation failures
- **Documentation**: Complete API documentation for all interfaces

## Conclusion

Milestone 8 successfully implements the foundation for tool integration in the Enterprise AI Assistant. The implementation provides:

- Comprehensive tool management interfaces
- OpenAPI/Swagger specification import
- MCP tool integration framework
- Tool marketplace foundation
- Robust parameter validation system
- Extensible architecture for future tool types

This foundation enables users to easily import and use external APIs, connect to MCP-compatible services, and discover new tools through the marketplace. The system is designed to be extensible, allowing for the addition of new tool types and capabilities as the AI landscape evolves.
