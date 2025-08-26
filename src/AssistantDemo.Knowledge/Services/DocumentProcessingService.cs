using AssistantDemo.Core.Entities;
using AssistantDemo.Knowledge.Interfaces;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.Knowledge.Services;

public class DocumentProcessingService : IDocumentProcessingService
{
    private readonly ILogger<DocumentProcessingService> _logger;
    private readonly IEnumerable<IDocumentProcessor> _processors;
    private readonly IChunkingService _chunkingService;
    
    public DocumentProcessingService(
        ILogger<DocumentProcessingService> logger,
        IEnumerable<IDocumentProcessor> processors,
        IChunkingService chunkingService)
    {
        _logger = logger;
        _processors = processors;
        _chunkingService = chunkingService;
    }
    
    public async Task<DocumentProcessingResult> ProcessDocumentAsync(Stream fileStream, string fileName, string contentType, long fileSize)
    {
        var startTime = DateTime.UtcNow;
        
        try
        {
            // Find appropriate processor
            var processor = _processors.FirstOrDefault(p => p.CanProcess(fileName, contentType, fileSize));
            
            if (processor == null)
            {
                var supportedTypes = await GetSupportedFileTypesAsync();
                throw new InvalidOperationException(
                    $"No processor found for file {fileName} (Content-Type: {contentType}, Size: {fileSize} bytes). " +
                    $"Supported types: {string.Join(", ", supportedTypes)}");
            }
            
            _logger.LogInformation("Processing document {FileName} using {ProcessorType}", 
                fileName, processor.GetType().Name);
            
            // Process document
            var result = await processor.ProcessAsync(fileStream, fileName, contentType);
            
            if (result.IsSuccess)
            {
                _logger.LogInformation("Successfully processed document {FileName} in {ProcessingTime}ms", 
                    fileName, result.ProcessingTime.TotalMilliseconds);
            }
            else
            {
                _logger.LogError("Failed to process document {FileName}: {Errors}", 
                    fileName, string.Join(", ", result.Errors));
            }
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error processing document {FileName}", fileName);
            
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
    
    public async Task<List<string>> GetSupportedFileTypesAsync()
    {
        var supportedTypes = new List<string>();
        
        foreach (var processor in _processors)
        {
            supportedTypes.Add($"{processor.SupportedFileType} ({processor.SupportedExtension})");
        }
        
        return supportedTypes;
    }
    
    public async Task<DocumentProcessingResult> ReprocessDocumentAsync(Guid documentId, string tenantCode)
    {
        // This would typically involve:
        // 1. Retrieving the document from storage
        // 2. Re-processing it with current processors
        // 3. Updating the document and its chunks
        // 4. Re-indexing if necessary
        
        _logger.LogInformation("Reprocessing document {DocumentId} for tenant {TenantCode}", documentId, tenantCode);
        
        // Placeholder implementation
        return new DocumentProcessingResult
        {
            IsSuccess = true,
            ProcessedAt = DateTime.UtcNow,
            ProcessingTime = TimeSpan.Zero,
            ChunkCount = 0,
            TotalTokens = 0,
            ProcessingCost = 0.0,
            Warnings = new List<string> { "Reprocessing not yet implemented" },
            Errors = new List<string>(),
            ProcessingMetrics = new Dictionary<string, object>()
        };
    }
}

