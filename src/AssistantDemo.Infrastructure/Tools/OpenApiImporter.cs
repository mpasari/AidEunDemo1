using AssistantDemo.Core.Interfaces;
using AssistantDemo.Core.Tools;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AssistantDemo.Infrastructure.Tools;

public class OpenApiImporter : IOpenApiImporter
{
    private readonly ILogger<OpenApiImporter> _logger;

    public OpenApiImporter(ILogger<OpenApiImporter> logger)
    {
        _logger = logger;
    }

    public async Task<ITool> ImportFromUrlAsync(string url, Guid tenantId, CancellationToken cancellationToken = default)
    {
        try
        {
            using var httpClient = new HttpClient();
            var content = await httpClient.GetStringAsync(url, cancellationToken);
            return await ImportFromContentAsync(content, tenantId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to import OpenAPI specification from URL: {Url}", url);
            throw new InvalidOperationException($"Failed to import OpenAPI specification from URL: {url}", ex);
        }
    }

    public async Task<ITool> ImportFromFileAsync(string filePath, Guid tenantId, CancellationToken cancellationToken = default)
    {
        try
        {
            var content = await File.ReadAllTextAsync(filePath, cancellationToken);
            return await ImportFromContentAsync(content, tenantId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to import OpenAPI specification from file: {FilePath}", filePath);
            throw new InvalidOperationException($"Failed to import OpenAPI specification from file: {filePath}", ex);
        }
    }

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
            
            _logger.LogInformation("Successfully imported OpenAPI tool: {ToolName} with {FunctionCount} functions", 
                tool.Name, tool.Functions.Count());
            
            return tool;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to import OpenAPI specification content");
            throw new InvalidOperationException("Failed to import OpenAPI specification content", ex);
        }
    }

    public Task<bool> ValidateSpecificationAsync(string openApiContent, CancellationToken cancellationToken = default)
    {
        try
        {
            var openApiDoc = JsonSerializer.Deserialize<JsonElement>(openApiContent);
            
            // Check required properties
            if (!openApiDoc.TryGetProperty("openapi", out _))
                return Task.FromResult(false);
                
            if (!openApiDoc.TryGetProperty("info", out var info))
                return Task.FromResult(false);
                
            if (!info.TryGetProperty("title", out _))
                return Task.FromResult(false);
                
            if (!openApiDoc.TryGetProperty("paths", out _))
                return Task.FromResult(false);
                
            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    public Task<IEnumerable<string>> GetValidationErrorsAsync(string openApiContent, CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();
        
        try
        {
            var openApiDoc = JsonSerializer.Deserialize<JsonElement>(openApiContent);
            
            if (!openApiDoc.TryGetProperty("openapi", out _))
                errors.Add("Missing 'openapi' version");
                
            if (!openApiDoc.TryGetProperty("info", out var info))
                errors.Add("Missing 'info' section");
            else
            {
                if (!info.TryGetProperty("title", out _))
                    errors.Add("Missing 'info.title'");
                    
                if (!info.TryGetProperty("version", out _))
                    errors.Add("Missing 'info.version'");
            }
            
            if (!openApiDoc.TryGetProperty("paths", out _))
                errors.Add("Missing 'paths' section");
        }
        catch (Exception ex)
        {
            errors.Add($"Invalid JSON format: {ex.Message}");
        }
        
        return Task.FromResult<IEnumerable<string>>(errors);
    }

    public async Task<ITool> ImportWithOptionsAsync(string openApiContent, OpenApiImportOptions options, CancellationToken cancellationToken = default)
    {
        // Note: This method needs a tenantId parameter, but OpenApiImportOptions doesn't have one
        // For now, we'll use a default tenant ID - this should be fixed in the interface
        var defaultTenantId = Guid.Empty; // This is a temporary fix
        var tool = await ImportFromContentAsync(openApiContent, defaultTenantId, cancellationToken);
        
        // Apply options
        if (tool is OpenApiTool openApiTool)
        {
            if (!string.IsNullOrEmpty(options.ToolName))
                openApiTool.SetName(options.ToolName);
                
            if (!string.IsNullOrEmpty(options.ToolDescription))
                openApiTool.SetDescription(options.ToolDescription);
                
            if (!string.IsNullOrEmpty(options.ToolVersion))
                openApiTool.SetVersion(options.ToolVersion);
        }
        
        return tool;
    }

    public Task<OpenApiImportPreview> PreviewImportAsync(string openApiContent, OpenApiImportOptions options, CancellationToken cancellationToken = default)
    {
        try
        {
            var openApiDoc = JsonSerializer.Deserialize<JsonElement>(openApiContent);
            var info = openApiDoc.GetProperty("info");
            
            var title = options.ToolName ?? info.GetProperty("title").GetString() ?? "Imported API Tool";
            var description = options.ToolDescription ?? info.GetProperty("description").GetString() ?? "Tool imported from OpenAPI specification";
            
            var paths = openApiDoc.GetProperty("paths");
            var endpointCount = paths.EnumerateObject().Count();
            var functionCount = CountOperations(paths);
            
            var tags = new List<string>();
            if (openApiDoc.TryGetProperty("tags", out var tagsElement))
            {
                tags = tagsElement.EnumerateArray()
                    .Select(t => t.GetProperty("name").GetString())
                    .Where(t => !string.IsNullOrEmpty(t))
                    .ToList()!;
            }
            
            return Task.FromResult<OpenApiImportPreview>(new OpenApiImportPreviewImpl
            {
                ToolName = title,
                ToolDescription = description,
                EndpointCount = endpointCount,
                FunctionCount = functionCount,
                Categories = tags,
                Tags = tags,
                Metadata = new Dictionary<string, object>()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to preview OpenAPI import");
            throw;
        }
    }

    public Task<OpenApiMetadata> ExtractMetadataAsync(string openApiContent, CancellationToken cancellationToken = default)
    {
        try
        {
            var openApiDoc = JsonSerializer.Deserialize<JsonElement>(openApiContent);
            var info = openApiDoc.GetProperty("info");
            
            var servers = new List<string>();
            if (openApiDoc.TryGetProperty("servers", out var serversElement))
            {
                servers = serversElement.EnumerateArray()
                    .Select(s => s.GetProperty("url").GetString())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .ToList()!;
            }
            
            var tags = new List<string>();
            if (openApiDoc.TryGetProperty("tags", out var tagsElement))
            {
                tags = tagsElement.EnumerateArray()
                    .Select(t => t.GetProperty("name").GetString())
                    .Where(t => !string.IsNullOrEmpty(t))
                    .ToList()!;
            }
            
            return Task.FromResult<OpenApiMetadata>(new OpenApiMetadataImpl
            {
                Title = info.GetProperty("title").GetString() ?? "",
                Description = info.GetProperty("description").GetString() ?? "",
                Version = info.GetProperty("version").GetString() ?? "",
                ContactName = info.TryGetProperty("contact", out var contact) && contact.TryGetProperty("name", out var contactName) ? contactName.GetString() ?? "" : "",
                ContactEmail = info.TryGetProperty("contact", out var contact2) && contact2.TryGetProperty("email", out var contactEmail) ? contactEmail.GetString() ?? "" : "",
                LicenseName = info.TryGetProperty("license", out var license) && license.TryGetProperty("name", out var licenseName) ? licenseName.GetString() ?? "" : "",
                LicenseUrl = info.TryGetProperty("license", out var license2) && license2.TryGetProperty("url", out var licenseUrl) ? licenseUrl.GetString() ?? "" : "",
                Servers = servers ?? new List<string>(),
                Tags = tags ?? new List<string>(),
                Extensions = new Dictionary<string, object>()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to extract OpenAPI metadata");
            throw;
        }
    }

    public Task<IEnumerable<string>> GetSupportedFormatsAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IEnumerable<string>>(new[] { "json", "yaml" });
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
                    var description = operationObj.TryGetProperty("description", out var descProp) ? descProp.GetString() : "";
                    
                    // Parse parameters
                    var parameters = new List<IToolParameter>();
                    if (operationObj.TryGetProperty("parameters", out var paramsElement))
                    {
                        parameters = await ParseParametersAsync(paramsElement, cancellationToken);
                    }
                    
                    // Parse request body
                    if (operationObj.TryGetProperty("requestBody", out var requestBody))
                    {
                        var bodyParam = await ParseRequestBodyAsync(requestBody, cancellationToken);
                        if (bodyParam != null)
                            parameters.Add(bodyParam);
                    }
                    
                    // Create function
                    var function = new OpenApiToolFunction(
                        Guid.NewGuid(),
                        functionName ?? $"{httpMethod.ToUpper()}_{path.Name}",
                        summary ?? description ?? $"Execute {httpMethod.ToUpper()} on {path.Name}",
                        httpMethod.ToUpper(),
                        parameters,
                        null // Return type will be determined at runtime
                    );
                    
                    tool.AddFunction(function);
                }
            }
        }
    }

    private Task<List<IToolParameter>> ParseParametersAsync(JsonElement parameters, CancellationToken cancellationToken)
    {
        var result = new List<IToolParameter>();
        
        foreach (var param in parameters.EnumerateArray())
        {
            var name = param.GetProperty("name").GetString();
            var description = param.TryGetProperty("description", out var desc) ? desc.GetString() : "";
            var required = param.TryGetProperty("required", out var req) && req.GetBoolean();
            var type = param.TryGetProperty("schema", out var schema) && schema.TryGetProperty("type", out var typeProp) ? typeProp.GetString() : "string";
            
            var parameter = new OpenApiToolParameter(
                name ?? "unknown",
                description ?? "",
                type ?? "string",
                required,
                null
            );
            
            result.Add(parameter);
        }
        
        return Task.FromResult(result);
    }

    private Task<IToolParameter?> ParseRequestBodyAsync(JsonElement requestBody, CancellationToken cancellationToken)
    {
        if (requestBody.TryGetProperty("content", out var content))
        {
            var firstContent = content.EnumerateObject().FirstOrDefault();
            if (firstContent.Value.ValueKind != JsonValueKind.Undefined)
            {
                var schema = firstContent.Value.TryGetProperty("schema", out var schemaProp) ? schemaProp : default;
                var type = schema.ValueKind != JsonValueKind.Undefined && schema.TryGetProperty("type", out var typeProp) ? typeProp.GetString() : "object";
                
                return Task.FromResult<IToolParameter?>(new OpenApiToolParameter(
                    "body",
                    "Request body",
                    type ?? "object",
                    requestBody.TryGetProperty("required", out var req) && req.GetBoolean(),
                    null
                ));
            }
        }
        
        return Task.FromResult<IToolParameter?>(null);
    }

    private int CountOperations(JsonElement paths)
    {
        var count = 0;
        foreach (var path in paths.EnumerateObject())
        {
            count += path.Value.EnumerateObject().Count();
        }
        return count;
    }
}

// Implementation classes for interfaces
public class OpenApiImportPreviewImpl : OpenApiImportPreview
{
    public string ToolName { get; set; } = "";
    public string ToolDescription { get; set; } = "";
    public int EndpointCount { get; set; }
    public int FunctionCount { get; set; }
    public IEnumerable<string> Categories { get; set; } = Enumerable.Empty<string>();
    public IEnumerable<string> Tags { get; set; } = Enumerable.Empty<string>();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class OpenApiMetadataImpl : OpenApiMetadata
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Version { get; set; } = "";
    public string ContactName { get; set; } = "";
    public string ContactEmail { get; set; } = "";
    public string LicenseName { get; set; } = "";
    public string LicenseUrl { get; set; } = "";
    public IEnumerable<string> Servers { get; set; } = Enumerable.Empty<string>();
    public IEnumerable<string> Tags { get; set; } = Enumerable.Empty<string>();
    public Dictionary<string, object> Extensions { get; set; } = new();
}
