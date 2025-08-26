using AssistantDemo.Core.Entities;

namespace AssistantDemo.Knowledge.Interfaces;

public interface IChunkingService
{
    string Strategy { get; }
    int DefaultChunkSize { get; }
    int DefaultChunkOverlap { get; }
    
    Task<List<DocumentChunk>> ChunkDocumentAsync(string content, ChunkingOptions options);
    Task<List<DocumentChunk>> ChunkDocumentAsync(KnowledgeDocument document, ChunkingOptions options);
    Task<List<DocumentChunk>> ChunkTextAsync(string text, ChunkingOptions options);
    Task<List<DocumentChunk>> ChunkTextAsync(string text, int chunkSize, int chunkOverlap = 0);
    
    Task<ChunkingResult> ValidateChunksAsync(List<DocumentChunk> chunks);
    Task<List<DocumentChunk>> OptimizeChunksAsync(List<DocumentChunk> chunks, ChunkingOptions options);
}

public record ChunkingOptions
{
    public int ChunkSize { get; init; } = 1000;
    public int ChunkOverlap { get; init; } = 200;
    public string Strategy { get; init; } = "fixed"; // fixed, semantic, hybrid
    public bool PreserveParagraphs { get; init; } = true;
    public bool PreserveHeaders { get; init; } = true;
    public bool PreserveLists { get; init; } = true;
    public List<string> Delimiters { get; init; } = new() { "\n\n", "\n", ". ", "! ", "? " };
    public Dictionary<string, object> AdvancedOptions { get; init; } = new();
}

public record ChunkingResult
{
    public bool IsValid { get; init; }
    public List<string> Warnings { get; init; } = new();
    public List<string> Errors { get; init; } = new();
    public int TotalChunks { get; init; }
    public int TotalTokens { get; init; }
    public int TotalCharacters { get; init; }
    public TimeSpan ProcessingTime { get; init; }
    public Dictionary<string, object> Metrics { get; init; } = new();
}

