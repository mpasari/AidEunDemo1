using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class DocumentCollection : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = "General"; // General, Research, Legal, Technical, etc.
    public string? Tags { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsPublic { get; set; }
    public int DocumentCount { get; set; }
    public long TotalSizeBytes { get; set; }
    public DateTime? LastUpdatedAt { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
    
    // Additional properties expected by KnowledgeStore
    public List<Guid> DocumentIds { get; set; } = new();
    
    // Navigation properties
    public Guid KnowledgeStoreId { get; set; }
    public KnowledgeStore KnowledgeStore { get; set; } = null!;
    public List<Document> Documents { get; set; } = new();
}
