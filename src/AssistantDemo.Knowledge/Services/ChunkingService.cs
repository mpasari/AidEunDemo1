using AssistantDemo.Core.Entities;
using AssistantDemo.Knowledge.Interfaces;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.Knowledge.Services;

public class ChunkingService : IChunkingService
{
    private readonly ILogger<ChunkingService> _logger;
    
    public string Strategy => "hybrid";
    public int DefaultChunkSize => 1000;
    public int DefaultChunkOverlap => 200;
    
    public ChunkingService(ILogger<ChunkingService> logger)
    {
        _logger = logger;
    }
    
    public async Task<List<DocumentChunk>> ChunkDocumentAsync(string content, ChunkingOptions options)
    {
        var startTime = DateTime.UtcNow;
        
        try
        {
            var chunks = options.Strategy.ToLowerInvariant() switch
            {
                "fixed" => await ChunkByFixedSizeAsync(content, options),
                "semantic" => await ChunkBySemanticBoundariesAsync(content, options),
                "hybrid" => await ChunkByHybridStrategyAsync(content, options),
                _ => await ChunkByFixedSizeAsync(content, options)
            };
            
            var result = await ValidateChunksAsync(chunks);
            if (!result.IsValid)
            {
                _logger.LogWarning("Chunk validation failed: {Errors}", string.Join(", ", result.Errors));
            }
            
            _logger.LogInformation("Successfully chunked document into {ChunkCount} chunks using {Strategy} strategy", 
                chunks.Count, options.Strategy);
            
            return chunks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to chunk document");
            return new List<DocumentChunk>();
        }
    }
    
    public async Task<List<DocumentChunk>> ChunkDocumentAsync(KnowledgeDocument document, ChunkingOptions options)
    {
        if (string.IsNullOrEmpty(document.Content))
        {
            _logger.LogWarning("Document {DocumentId} has no content to chunk", document.Id);
            return new List<DocumentChunk>();
        }
        
        return await ChunkDocumentAsync(document.Content, options);
    }
    
    public async Task<List<DocumentChunk>> ChunkTextAsync(string text, ChunkingOptions options)
    {
        return await ChunkDocumentAsync(text, options);
    }
    
    public async Task<List<DocumentChunk>> ChunkTextAsync(string text, int chunkSize, int chunkOverlap = 0)
    {
        var options = new ChunkingOptions
        {
            ChunkSize = chunkSize,
            ChunkOverlap = chunkOverlap,
            Strategy = "fixed"
        };
        
        return await ChunkTextAsync(text, options);
    }
    
    public async Task<ChunkingResult> ValidateChunksAsync(List<DocumentChunk> chunks)
    {
        var result = new ChunkingResult
        {
            IsValid = true,
            TotalChunks = chunks.Count,
            TotalTokens = chunks.Sum(c => c.TokenCount),
            TotalCharacters = chunks.Sum(c => c.CharacterCount),
            ProcessingTime = TimeSpan.Zero,
            Warnings = new List<string>(),
            Errors = new List<string>(),
            Metrics = new Dictionary<string, object>()
        };
        
        if (chunks.Count == 0)
        {
            return result with { IsValid = false, Errors = new List<string> { "No chunks generated" } };
        }
        
        // Validate chunk sizes
        var oversizedChunks = chunks.Where(c => c.CharacterCount > 2000).ToList();
        var warnings = new List<string>();
        if (oversizedChunks.Any())
        {
            warnings.Add($"{oversizedChunks.Count} chunks exceed recommended size (2000 characters)");
        }
        
        // Validate chunk overlap
        var chunksWithOverlap = chunks.Where(c => c.Metadata.ContainsKey("overlap")).ToList();
        var metrics = new Dictionary<string, object>(result.Metrics) { ["chunksWithOverlap"] = chunksWithOverlap.Count };
        
        // Validate content integrity
        var emptyChunks = chunks.Where(c => string.IsNullOrWhiteSpace(c.Content)).ToList();
        var errors = new List<string>();
        var isValid = true;
        
        if (emptyChunks.Any())
        {
            isValid = false;
            errors.Add($"{emptyChunks.Count} chunks have empty content");
        }
        
        return result with 
        { 
            IsValid = isValid, 
            Warnings = warnings, 
            Errors = errors, 
            Metrics = metrics 
        };
    }
    
    public async Task<List<DocumentChunk>> OptimizeChunksAsync(List<DocumentChunk> chunks, ChunkingOptions options)
    {
        var optimizedChunks = new List<DocumentChunk>();
        
        foreach (var chunk in chunks)
        {
            var optimizedChunk = new DocumentChunk
            {
                Id = chunk.Id,
                DocumentId = chunk.DocumentId,
                ChunkIndex = chunk.ChunkIndex,
                Content = chunk.Content.Trim(),
                ContentHash = chunk.ContentHash,
                TokenCount = chunk.TokenCount,
                CharacterCount = chunk.CharacterCount,
                Embedding = chunk.Embedding,
                EmbeddingModel = chunk.EmbeddingModel,
                CreatedAt = chunk.CreatedAt,
                Metadata = chunk.Metadata,
                Summary = chunk.Summary,
                Keywords = chunk.Keywords,
                RelevanceScore = chunk.RelevanceScore
            };
            
            // Remove excessive whitespace
            optimizedChunk.Content = System.Text.RegularExpressions.Regex.Replace(
                optimizedChunk.Content, @"\s+", " ");
            
            // Update character count
            optimizedChunk.CharacterCount = optimizedChunk.Content.Length;
            
            optimizedChunks.Add(optimizedChunk);
        }
        
        return optimizedChunks;
    }
    
    private async Task<List<DocumentChunk>> ChunkByFixedSizeAsync(string content, ChunkingOptions options)
    {
        var chunks = new List<DocumentChunk>();
        var startIndex = 0;
        var chunkIndex = 0;
        
        while (startIndex < content.Length)
        {
            var endIndex = Math.Min(startIndex + options.ChunkSize, content.Length);
            
            // Try to find a good break point
            if (endIndex < content.Length)
            {
                endIndex = FindBreakPoint(content, startIndex, endIndex, options);
            }
            
            var chunkContent = content.Substring(startIndex, endIndex - startIndex);
            
            var chunk = new DocumentChunk
            {
                Id = Guid.NewGuid(),
                ChunkIndex = chunkIndex,
                Content = chunkContent,
                ContentHash = ComputeContentHash(chunkContent),
                TokenCount = EstimateTokenCount(chunkContent),
                CharacterCount = chunkContent.Length,
                CreatedAt = DateTime.UtcNow,
                Metadata = new Dictionary<string, object>
                {
                    ["chunkingStrategy"] = "fixed",
                    ["chunkSize"] = options.ChunkSize,
                    ["chunkOverlap"] = options.ChunkOverlap,
                    ["startPosition"] = startIndex,
                    ["endPosition"] = endIndex
                }
            };
            
            chunks.Add(chunk);
            
            startIndex = endIndex - options.ChunkOverlap;
            if (startIndex >= endIndex) startIndex = endIndex;
            chunkIndex++;
        }
        
        return chunks;
    }
    
    private async Task<List<DocumentChunk>> ChunkBySemanticBoundariesAsync(string content, ChunkingOptions options)
    {
        var chunks = new List<DocumentChunk>();
        var sentences = SplitIntoSentences(content);
        var currentChunk = new List<string>();
        var currentSize = 0;
        var chunkIndex = 0;
        
        foreach (var sentence in sentences)
        {
            var sentenceSize = sentence.Length;
            
            if (currentSize + sentenceSize > options.ChunkSize && currentChunk.Count > 0)
            {
                // Create chunk from current sentences
                var chunkContent = string.Join(" ", currentChunk);
                chunks.Add(CreateChunk(chunkContent, chunkIndex, "semantic", currentSize));
                
                // Start new chunk with overlap
                var overlapSentences = currentChunk.TakeLast(2).ToList();
                currentChunk = overlapSentences;
                currentSize = overlapSentences.Sum(s => s.Length);
                chunkIndex++;
            }
            
            currentChunk.Add(sentence);
            currentSize += sentenceSize;
        }
        
        // Add final chunk
        if (currentChunk.Count > 0)
        {
            var chunkContent = string.Join(" ", currentChunk);
            chunks.Add(CreateChunk(chunkContent, chunkIndex, "semantic", currentSize));
        }
        
        return chunks;
    }
    
    private async Task<List<DocumentChunk>> ChunkByHybridStrategyAsync(string content, ChunkingOptions options)
    {
        // Use semantic boundaries for primary chunking, fall back to fixed size if needed
        var semanticChunks = await ChunkBySemanticBoundariesAsync(content, options);
        
        // If chunks are too large, apply fixed-size chunking
        var optimizedChunks = new List<DocumentChunk>();
        
        foreach (var chunk in semanticChunks)
        {
            if (chunk.CharacterCount <= options.ChunkSize)
            {
                optimizedChunks.Add(chunk);
            }
            else
            {
                var subChunks = await ChunkByFixedSizeAsync(chunk.Content, options);
                foreach (var subChunk in subChunks)
                {
                    subChunk.Metadata["parentChunkId"] = chunk.Id;
                    subChunk.Metadata["chunkingStrategy"] = "hybrid-fixed";
                    optimizedChunks.Add(subChunk);
                }
            }
        }
        
        return optimizedChunks;
    }
    
    private int FindBreakPoint(string content, int startIndex, int endIndex, ChunkingOptions options)
    {
        // Look for natural break points
        var breakChars = new[] { '.', '!', '?', '\n', '\r' };
        
        for (int i = endIndex - 1; i > startIndex; i--)
        {
            if (breakChars.Contains(content[i]))
            {
                return i + 1;
            }
        }
        
        // If no natural break point found, look for spaces
        for (int i = endIndex - 1; i > startIndex; i--)
        {
            if (char.IsWhiteSpace(content[i]))
            {
                return i + 1;
            }
        }
        
        return endIndex;
    }
    
    private List<string> SplitIntoSentences(string content)
    {
        var sentences = new List<string>();
        var currentSentence = new System.Text.StringBuilder();
        
        foreach (var c in content)
        {
            currentSentence.Append(c);
            
            if (c == '.' || c == '!' || c == '?')
            {
                var sentence = currentSentence.ToString().Trim();
                if (!string.IsNullOrEmpty(sentence))
                {
                    sentences.Add(sentence);
                }
                currentSentence.Clear();
            }
        }
        
        // Add any remaining content
        var remaining = currentSentence.ToString().Trim();
        if (!string.IsNullOrEmpty(remaining))
        {
            sentences.Add(remaining);
        }
        
        return sentences;
    }
    
    private DocumentChunk CreateChunk(string content, int chunkIndex, string strategy, int size)
    {
        return new DocumentChunk
        {
            Id = Guid.NewGuid(),
            ChunkIndex = chunkIndex,
            Content = content,
            ContentHash = ComputeContentHash(content),
            TokenCount = EstimateTokenCount(content),
            CharacterCount = content.Length,
            CreatedAt = DateTime.UtcNow,
            Metadata = new Dictionary<string, object>
            {
                ["chunkingStrategy"] = strategy,
                ["chunkSize"] = size
            }
        };
    }
    
    private string ComputeContentHash(string content)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(content);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
    
    private int EstimateTokenCount(string text)
    {
        // Rough estimation: 1 token ≈ 4 characters for English text
        return (int)Math.Ceiling(text.Length / 4.0);
    }
}

