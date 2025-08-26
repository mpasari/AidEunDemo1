using Microsoft.Extensions.Logging;
using Moq;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.Infrastructure.Tools;
using Xunit;

namespace AssistantDemo.UnitTests.Tools;

public class OpenApiImporterTests
{
    private readonly Mock<ILogger<OpenApiImporter>> _mockLogger;
    private readonly OpenApiImporter _importer;
    
    public OpenApiImporterTests()
    {
        _mockLogger = new Mock<ILogger<OpenApiImporter>>();
        _importer = new OpenApiImporter(_mockLogger.Object);
    }
    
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
        
        var createPetFunction = functions.FirstOrDefault(f => f.Name == "createPet");
        Assert.NotNull(createPetFunction);
        Assert.Equal("POST", createPetFunction.Category);
        Assert.True(createPetFunction.IsActive);
    }
    
    [Fact]
    public async Task ImportFromContentAsync_ValidOpenApiSpec_CreatesParameters()
    {
        // Arrange
        var openApiSpec = GetValidOpenApiSpec();
        var tenantId = Guid.NewGuid();
        
        // Act
        var tool = await _importer.ImportFromContentAsync(openApiSpec, tenantId);
        
        // Assert
        Assert.NotNull(tool);
        var functions = tool.Functions.ToList();
        
        var getPetsFunction = functions.FirstOrDefault(f => f.Name == "getPets");
        Assert.NotNull(getPetsFunction);
        var parameters = getPetsFunction.Parameters.ToList();
        Assert.Equal(1, parameters.Count);
        
        var limitParam = parameters.FirstOrDefault(p => p.Name == "limit");
        Assert.NotNull(limitParam);
        Assert.Equal("integer", limitParam.Type);
        Assert.False(limitParam.IsRequired);
        
        var createPetFunction = functions.FirstOrDefault(f => f.Name == "createPet");
        Assert.NotNull(createPetFunction);
        var createParams = createPetFunction.Parameters.ToList();
        Assert.Equal(1, createParams.Count);
        
        var bodyParam = createParams.FirstOrDefault(p => p.Name == "body");
        Assert.NotNull(bodyParam);
        Assert.Equal("object", bodyParam.Type);
        Assert.True(bodyParam.IsRequired);
    }
    
    [Fact]
    public async Task ValidateSpecificationAsync_ValidSpec_ReturnsTrue()
    {
        // Arrange
        var openApiSpec = GetValidOpenApiSpec();
        
        // Act
        var isValid = await _importer.ValidateSpecificationAsync(openApiSpec);
        
        // Assert
        Assert.True(isValid);
    }
    
    [Fact]
    public async Task ValidateSpecificationAsync_InvalidSpec_ReturnsFalse()
    {
        // Arrange
        var invalidSpec = "{}";
        
        // Act
        var isValid = await _importer.ValidateSpecificationAsync(invalidSpec);
        
        // Assert
        Assert.False(isValid);
    }
    
    [Fact]
    public async Task GetValidationErrorsAsync_InvalidSpec_ReturnsErrors()
    {
        // Arrange
        var invalidSpec = "{}";
        
        // Act
        var errors = await _importer.GetValidationErrorsAsync(invalidSpec);
        
        // Assert
        var errorList = errors.ToList();
        Assert.NotEmpty(errorList);
        Assert.Contains("Missing 'openapi' version", errorList);
        Assert.Contains("Missing 'info' section", errorList);
        Assert.Contains("Missing 'paths' section", errorList);
    }
    
    [Fact]
    public async Task PreviewImportAsync_ValidSpec_ReturnsPreview()
    {
        // Arrange
        var openApiSpec = GetValidOpenApiSpec();
        var options = new OpenApiImportOptions
        {
            ToolName = "Custom Pet Store",
            ToolDescription = "Custom description",
            TenantId = Guid.NewGuid()
        };
        
        // Act
        var preview = await _importer.PreviewImportAsync(openApiSpec, options);
        
        // Assert
        Assert.NotNull(preview);
        Assert.Equal("Custom Pet Store", preview.ToolName);
        Assert.Equal("Custom description", preview.ToolDescription);
        Assert.Equal(1, preview.EndpointCount);
        Assert.Equal(2, preview.FunctionCount);
    }
    
    [Fact]
    public async Task ExtractMetadataAsync_ValidSpec_ReturnsMetadata()
    {
        // Arrange
        var openApiSpec = GetValidOpenApiSpec();
        
        // Act
        var metadata = await _importer.ExtractMetadataAsync(openApiSpec);
        
        // Assert
        Assert.NotNull(metadata);
        Assert.Equal("Pet Store API", metadata.Title);
        Assert.Equal("A sample Pet Store API", metadata.Description);
        Assert.Equal("1.0.0", metadata.Version);
        Assert.Equal("https://petstore.swagger.io/v1", metadata.Servers.First());
    }
    
    private static string GetValidOpenApiSpec()
    {
        return """
        {
          "openapi": "3.0.0",
          "info": {
            "title": "Pet Store API",
            "description": "A sample Pet Store API",
            "version": "1.0.0"
          },
          "servers": [
            {
              "url": "https://petstore.swagger.io/v1"
            }
          ],
          "paths": {
            "/pets": {
              "get": {
                "operationId": "getPets",
                "summary": "List all pets",
                "parameters": [
                  {
                    "name": "limit",
                    "in": "query",
                    "description": "Maximum number of pets to return",
                    "required": false,
                    "schema": {
                      "type": "integer",
                      "default": 20
                    }
                  }
                ]
              },
              "post": {
                "operationId": "createPet",
                "summary": "Create a pet",
                "requestBody": {
                  "description": "Pet to create",
                  "required": true,
                  "content": {
                    "application/json": {
                      "schema": {
                        "type": "object"
                      }
                    }
                  }
                }
              }
            }
          }
        }
        """;
    }
}
