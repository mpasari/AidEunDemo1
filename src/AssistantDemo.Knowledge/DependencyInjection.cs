using Microsoft.Extensions.DependencyInjection;
using AssistantDemo.Knowledge.Interfaces;
using AssistantDemo.Knowledge.Services;
using AssistantDemo.Knowledge.Services.DocumentProcessors;

namespace AssistantDemo.Knowledge;

public static class DependencyInjection
{
    public static IServiceCollection AddKnowledgeServices(this IServiceCollection services)
    {
        // Core services
        services.AddScoped<IKnowledgeService, KnowledgeService>();
        services.AddScoped<IDocumentProcessingService, DocumentProcessingService>();
        services.AddScoped<IChunkingService, ChunkingService>();
        services.AddScoped<IEmbeddingService, EmbeddingService>();
        services.AddScoped<IVectorDatabaseService, MockVectorDatabaseService>();
        services.AddScoped<ISearchService, SearchService>();
        
        // Document processors
        services.AddScoped<IDocumentProcessor, TextDocumentProcessor>();
        
        // HTTP client for embedding service
        services.AddHttpClient();
        
        return services;
    }
}

