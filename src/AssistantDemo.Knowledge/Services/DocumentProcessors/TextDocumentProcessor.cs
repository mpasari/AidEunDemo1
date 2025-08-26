using AssistantDemo.Core.Entities;
using AssistantDemo.Knowledge.Interfaces;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.Knowledge.Services.DocumentProcessors;

public class TextDocumentProcessor : IDocumentProcessor
{
    private readonly ILogger<TextDocumentProcessor> _logger;
    
    public string SupportedFileType => "text/plain";
    public string SupportedExtension => ".txt";
    public long MaxFileSize => 10 * 1024 * 1024; // 10MB
    
    public TextDocumentProcessor(ILogger<TextDocumentProcessor> logger)
    {
        _logger = logger;
    }
    
    public async Task<DocumentProcessingResult> ProcessAsync(Stream fileStream, string fileName, string contentType)
    {
        var startTime = DateTime.UtcNow;
        
        try
        {
            var text = await ExtractTextAsync(fileStream);
            var metadata = await ExtractMetadataAsync(fileStream);
            
            var result = new DocumentProcessingResult
            {
                IsSuccess = true,
                ProcessedAt = DateTime.UtcNow,
                ProcessingTime = DateTime.UtcNow - startTime,
                ChunkCount = 1, // Text files are typically processed as single chunks
                TotalTokens = EstimateTokenCount(text),
                ProcessingCost = 0.0, // Will be calculated based on actual token usage
                Warnings = new List<string>(),
                Errors = new List<string>(),
                ProcessingMetrics = new Dictionary<string, object>
                {
                    ["fileSize"] = fileStream.Length,
                    ["characterCount"] = text.Length,
                    ["wordCount"] = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length,
                    ["lineCount"] = text.Split('\n').Length
                }
            };
            
            _logger.LogInformation("Successfully processed text document {FileName} in {ProcessingTime}ms", 
                fileName, result.ProcessingTime.TotalMilliseconds);
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process text document {FileName}", fileName);
            
            return new DocumentProcessingResult
            {
                IsSuccess = false,
                ProcessedAt = DateTime.UtcNow,
                ProcessingTime = DateTime.UtcNow - startTime,
                Errors = new List<string> { ex.Message },
                ProcessingMetrics = new Dictionary<string, object>()
            };
        }
    }
    
    public async Task<string> ExtractTextAsync(Stream fileStream)
    {
        using var reader = new StreamReader(fileStream, leaveOpen: true);
        return await reader.ReadToEndAsync();
    }
    
    public async Task<List<string>> ExtractMetadataAsync(Stream fileStream)
    {
        var metadata = new List<string>();
        
        try
        {
            fileStream.Position = 0;
            using var reader = new StreamReader(fileStream, leaveOpen: true);
            var content = await reader.ReadToEndAsync();
            
            // Extract basic metadata
            metadata.Add($"ContentType:text/plain");
            metadata.Add($"CharacterCount:{content.Length}");
            metadata.Add($"WordCount:{content.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length}");
            metadata.Add($"LineCount:{content.Split('\n').Length}");
            metadata.Add($"HasUnicode:{content.Any(c => c > 127)}");
            
            // Detect language patterns (basic heuristics)
            if (content.Contains("the") && content.Contains("and") && content.Contains("of"))
                metadata.Add("Language:English");
            
            // Detect document type patterns
            if (content.Contains("Chapter") || content.Contains("Section"))
                metadata.Add("DocumentType:Structured");
            else if (content.Contains("Dear") && content.Contains("Sincerely"))
                metadata.Add("DocumentType:Letter");
            else if (content.Contains("Date:") && content.Contains("Subject:"))
                metadata.Add("DocumentType:Formal");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to extract metadata from text document");
        }
        
        return metadata;
    }
    
    public bool CanProcess(string fileName, string contentType, long fileSize)
    {
        if (fileSize > MaxFileSize)
            return false;
            
        if (!string.IsNullOrEmpty(contentType) && contentType.StartsWith("text/"))
            return true;
            
        if (!string.IsNullOrEmpty(fileName))
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension == SupportedExtension || extension == ".log" || extension == ".md";
        }
        
        return false;
    }
    
    private int EstimateTokenCount(string text)
    {
        // Rough estimation: 1 token ≈ 4 characters for English text
        return (int)Math.Ceiling(text.Length / 4.0);
    }
}

