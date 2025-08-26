namespace AssistantDemo.Core.Interfaces;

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

public interface OpenApiMetadata
{
    string Title { get; }
    string Description { get; }
    string Version { get; }
    string ContactName { get; }
    string ContactEmail { get; }
    string LicenseName { get; }
    string LicenseUrl { get; }
    IEnumerable<string> Servers { get; }
    IEnumerable<string> Tags { get; }
    Dictionary<string, object> Extensions { get; }
}
