using AssistantDemo.Core.Entities;

namespace AssistantDemo.Knowledge.Interfaces;

public interface IDocumentProcessor
{
    string SupportedFileType { get; }
    string SupportedExtension { get; }
    long MaxFileSize { get; }
    
    Task<DocumentProcessingResult> ProcessAsync(Stream fileStream, string fileName, string contentType);
    Task<string> ExtractTextAsync(Stream fileStream);
    Task<List<string>> ExtractMetadataAsync(Stream fileStream);
    bool CanProcess(string fileName, string contentType, long fileSize);
}

public interface IDocumentProcessingService
{
    Task<DocumentProcessingResult> ProcessDocumentAsync(Stream fileStream, string fileName, string contentType, long fileSize);
    Task<List<string>> GetSupportedFileTypesAsync();
    Task<DocumentProcessingResult> ReprocessDocumentAsync(Guid documentId, string tenantCode);
}

