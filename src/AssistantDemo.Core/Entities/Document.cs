using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class Document : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentHash { get; set; } = string.Empty;
    public string? Content { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
    public string Status { get; set; } = "Uploaded"; // Uploaded, Processing, Processed, Failed
    public string ProcessingStatus { get; set; } = "Pending"; // Pending, Processing, Completed, Failed
    public DateTime? ProcessingStartedAt { get; set; }
    public DateTime? ProcessingCompletedAt { get; set; }
    public string? ProcessingError { get; set; }
    public bool IsIndexed { get; set; }
    public DateTime? IndexedAt { get; set; }
    public int VectorCount { get; set; }
    public int AccessCount { get; set; }
    public DateTime? LastAccessedAt { get; set; }
    
    // Navigation properties
    public Guid KnowledgeStoreId { get; set; }
    public KnowledgeStore KnowledgeStore { get; set; } = null!;
    public Guid? CollectionId { get; set; }
    public DocumentCollection? Collection { get; set; }
    public Guid UploadedBy { get; set; }
    public User UploadedByUser { get; set; } = null!;
}
