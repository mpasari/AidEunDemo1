using AssistantDemo.Core.Entities;

namespace AssistantDemo.Knowledge.Interfaces;

public interface IKnowledgeService
{
    Task<KnowledgeStore> CreateKnowledgeStoreAsync(CreateKnowledgeStoreRequest request, string tenantCode, Guid userId);
    Task<KnowledgeStore?> GetKnowledgeStoreAsync(Guid storeId, string tenantCode);
    Task<List<KnowledgeStore>> GetKnowledgeStoresAsync(string tenantCode, Guid userId, KnowledgeStoreFilter filter);
    Task<KnowledgeStore> UpdateKnowledgeStoreAsync(Guid storeId, UpdateKnowledgeStoreRequest request, string tenantCode, Guid userId);
    Task<bool> DeleteKnowledgeStoreAsync(Guid storeId, string tenantCode, Guid userId);
    Task<KnowledgeDocument> UploadDocumentAsync(Guid storeId, UploadDocumentRequest request, string tenantCode, Guid userId);
    Task<KnowledgeDocument?> GetDocumentAsync(Guid documentId, string tenantCode);
    Task<List<KnowledgeDocument>> GetDocumentsAsync(Guid storeId, string tenantCode, DocumentFilter filter);
    Task<bool> DeleteDocumentAsync(Guid documentId, string tenantCode, Guid userId);
    Task<KnowledgeSearch> SearchAsync(Guid storeId, SearchRequest request, string tenantCode, Guid userId);
    Task<KnowledgeCollection> CreateCollectionAsync(Guid storeId, CreateCollectionRequest request, string tenantCode, Guid userId);
    Task<KnowledgeCollection?> GetCollectionAsync(Guid collectionId, string tenantCode);
    Task<List<KnowledgeCollection>> GetCollectionsAsync(Guid storeId, string tenantCode);
    Task<KnowledgeCollection> UpdateCollectionAsync(Guid collectionId, UpdateCollectionRequest request, string tenantCode, Guid userId);
    Task<bool> DeleteCollectionAsync(Guid collectionId, string tenantCode, Guid userId);
    Task<bool> AddDocumentToCollectionAsync(Guid collectionId, Guid documentId, string tenantCode, Guid userId);
    Task<bool> RemoveDocumentFromCollectionAsync(Guid collectionId, Guid documentId, string tenantCode, Guid userId);
    Task<KnowledgeIndex> CreateIndexAsync(Guid storeId, CreateIndexRequest request, string tenantCode, Guid userId);
    Task<KnowledgeIndex?> GetIndexAsync(Guid indexId, string tenantCode);
    Task<bool> RebuildIndexAsync(Guid indexId, string tenantCode, Guid userId);
    Task<DocumentProcessingResult> ProcessDocumentAsync(Guid documentId, string tenantCode);
    Task<List<DocumentChunk>> GetDocumentChunksAsync(Guid documentId, string tenantCode);
    Task<List<KnowledgeStorePermission>> GetStorePermissionsAsync(Guid storeId, string tenantCode);
    Task<bool> GrantPermissionAsync(Guid storeId, Guid userId, List<string> permissions, string tenantCode, Guid grantedBy);
    Task<bool> RevokePermissionAsync(Guid storeId, Guid userId, string tenantCode, Guid revokedBy);
}

public record CreateKnowledgeStoreRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public KnowledgeStoreType Type { get; init; }
    public KnowledgeStoreConfiguration Configuration { get; init; } = new();
    public List<string> Tags { get; init; } = new();
    public bool IsPublic { get; init; } = false;
    public string? ParentStoreId { get; init; }
    public List<string> SupportedDocumentTypes { get; init; } = new();
    public List<string> SupportedLanguages { get; init; } = new();
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record UpdateKnowledgeStoreRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public KnowledgeStoreConfiguration? Configuration { get; init; }
    public List<string>? Tags { get; init; }
    public bool? IsPublic { get; init; }
    public List<string>? SupportedDocumentTypes { get; init; }
    public List<string>? SupportedLanguages { get; init; }
    public Dictionary<string, object>? Metadata { get; init; }
}

public record UploadDocumentRequest
{
    public string Name { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public string FileExtension { get; init; } = string.Empty;
    public long FileSize { get; init; }
    public string Content { get; init; } = string.Empty;
    public List<string> Tags { get; init; } = new();
    public Dictionary<string, object> CustomProperties { get; init; } = new();
    public string? Summary { get; init; }
    public List<string> Keywords { get; init; } = new();
    public string? Language { get; init; }
    public DateTime? ExpiresAt { get; init; }
}

public record SearchRequest
{
    public string Query { get; init; } = string.Empty;
    public SearchType Type { get; init; } = SearchType.Hybrid;
    public SearchParameters Parameters { get; init; } = new();
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record CreateCollectionRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public List<string> Tags { get; init; } = new();
    public bool IsPublic { get; init; } = false;
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record UpdateCollectionRequest
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public List<string>? Tags { get; init; }
    public bool? IsPublic { get; init; }
    public Dictionary<string, object>? Metadata { get; init; }
}

public record CreateIndexRequest
{
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public IndexConfiguration Configuration { get; init; } = new();
    public Dictionary<string, object> Metadata { get; init; } = new();
}

public record KnowledgeStoreFilter
{
    public string? Name { get; init; }
    public KnowledgeStoreType? Type { get; init; }
    public List<string>? Tags { get; init; }
    public KnowledgeStoreStatus? Status { get; init; }
    public bool? IsPublic { get; init; }
    public DateTime? CreatedFrom { get; init; }
    public DateTime? CreatedTo { get; init; }
    public int Skip { get; init; } = 0;
    public int Take { get; init; } = 50;
    public string SortBy { get; init; } = "CreatedAt";
    public string SortOrder { get; init; } = "desc";
}

public record DocumentFilter
{
    public string? Name { get; init; }
    public string? ContentType { get; init; }
    public List<string>? Tags { get; init; }
    public DocumentStatus? Status { get; init; }
    public DateTime? UploadedFrom { get; init; }
    public DateTime? UploadedTo { get; init; }
    public DateTime? ProcessedFrom { get; init; }
    public DateTime? ProcessedTo { get; init; }
    public int Skip { get; init; } = 0;
    public int Take { get; init; } = 50;
    public string SortBy { get; init; } = "UploadedAt";
    public string SortOrder { get; init; } = "desc";
}
