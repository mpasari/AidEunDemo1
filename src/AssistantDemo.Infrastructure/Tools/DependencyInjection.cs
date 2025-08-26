using Microsoft.Extensions.DependencyInjection;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.Infrastructure.Tools;

namespace AssistantDemo.Infrastructure.Tools;

public static class DependencyInjection
{
    public static IServiceCollection AddToolServices(this IServiceCollection services)
    {
        // OpenAPI Importer
        services.AddScoped<IOpenApiImporter, OpenApiImporter>();
        
        // Tool Registry (placeholder - will be implemented in next phase)
        // services.AddScoped<IToolRegistry, ToolRegistry>();
        
        // Tool Marketplace (placeholder - will be implemented in next phase)
        // services.AddScoped<IToolMarketplace, ToolMarketplace>();
        
        // MCP Tools (placeholder - will be implemented in next phase)
        // services.AddScoped<IMcpTool, McpTool>();
        
        return services;
    }
}
