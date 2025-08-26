using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class KnowledgeStore
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public KnowledgeStoreStatus Status { get; set; }
    public KnowledgeStoreType Type { get; set; }
    public KnowledgeStoreConfiguration Configuration { get; set; } = new();
    public List<KnowledgeDocument> Documents { get; set; } = new();
    public List<KnowledgeCollection> Collections { get; set; } = new();
    public List<KnowledgeStoreTag> Tags { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
    public bool IsPublic { get; set; }
    public bool IsActive { get; set; }
    public string? ParentStoreId { get; set; }
    public List<string> SupportedDocumentTypes { get; set; } = new();
    public List<string> SupportedLanguages { get; set; } = new();
    public int DocumentCount { get; set; }
    public long TotalSize { get; set; }
    public DateTime? LastIndexed { get; set; }
    public DateTime? LastSearched { get; set; }
    public int SearchCount { get; set; }
}

public class KnowledgeStoreConfiguration
{
    public string VectorDatabaseType { get; set; } = string.Empty; // qdrant, pinecone, azure, etc.
    public string VectorDatabaseConnectionString { get; set; } = string.Empty;
    public string EmbeddingModel { get; set; } = string.Empty; // text-embedding-ada-002, etc.
    public int ChunkSize { get; set; } = 1000;
    public int ChunkOverlap { get; set; } = 200;
    public string ChunkingStrategy { get; set; } = string.Empty; // fixed, semantic, hybrid
    public List<string> AllowedFileTypes { get; set; } = new();
    public long MaxFileSize { get; set; } = 100 * 1024 * 1024; // 100MB
    public int MaxDocuments { get; set; } = 10000;
    public bool EnableFullTextSearch { get; set; } = true;
    public bool EnableVectorSearch { get; set; } = true;
    public bool EnableHybridSearch { get; set; } = true;
    public Dictionary<string, object> SearchSettings { get; set; } = new();
    public Dictionary<string, object> IndexingSettings { get; set; } = new();
    public Dictionary<string, object> SecuritySettings { get; set; } = new();
}

public class KnowledgeDocument
{
    public Guid Id { get; set; }
    public Guid KnowledgeStoreId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentHash { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public Guid UploadedBy { get; set; }
    public DateTime UploadedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public DateTime? IndexedAt { get; set; }
    public DocumentStatus Status { get; set; }
    public DocumentProcessingResult ProcessingResult { get; set; } = new();
    public List<DocumentChunk> Chunks { get; set; } = new();
    public List<DocumentMetadata> Metadata { get; set; } = new();
    public List<DocumentTag> Tags { get; set; } = new();
    public Dictionary<string, object> CustomProperties { get; set; } = new();
    public string? Content { get; set; }
    public string? Summary { get; set; }
    public List<string> Keywords { get; set; } = new();
    public string? Language { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public int AccessCount { get; set; }
    public DateTime? LastAccessed { get; set; }
}

public class DocumentChunk
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public int ChunkIndex { get; set; }
    public string Content { get; set; } = string.Empty;
    public string ContentHash { get; set; } = string.Empty;
    public int TokenCount { get; set; }
    public int CharacterCount { get; set; }
    public List<double> Embedding { get; set; } = new();
    public string? EmbeddingModel { get; set; }
    public DateTime CreatedAt { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
    public string? Summary { get; set; }
    public List<string> Keywords { get; set; } = new();
    public int RelevanceScore { get; set; }
}

public class DocumentMetadata
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Type { get; set; }
    public bool IsSearchable { get; set; }
    public bool IsIndexed { get; set; }
    public Dictionary<string, object> AdditionalInfo { get; set; } = new();
}

public class DocumentTag
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
}

public class DocumentProcessingResult
{
    public bool IsSuccess { get; set; }
    public DateTime ProcessedAt { get; set; }
    public TimeSpan ProcessingTime { get; set; }
    public int ChunkCount { get; set; }
    public int TotalTokens { get; set; }
    public double ProcessingCost { get; set; }
    public List<string> Warnings { get; set; } = new();
    public List<string> Errors { get; set; } = new();
    public Dictionary<string, object> ProcessingMetrics { get; set; } = new();
    public string? ProcessingLog { get; set; }
}

public class KnowledgeCollection
{
    public Guid Id { get; set; }
    public Guid KnowledgeStoreId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public bool IsPublic { get; set; }
    public List<Guid> DocumentIds { get; set; } = new();
    public List<KnowledgeCollectionTag> Tags { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
    public int DocumentCount { get; set; }
    public DateTime? LastUpdated { get; set; }
}

public class KnowledgeCollectionTag
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class KnowledgeStoreTag
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class KnowledgeSearch
{
    public Guid Id { get; set; }
    public Guid KnowledgeStoreId { get; set; }
    public string Query { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public Guid SearchedBy { get; set; }
    public DateTime SearchedAt { get; set; }
    public SearchType Type { get; set; }
    public SearchParameters Parameters { get; set; } = new();
    public List<SearchResult> Results { get; set; } = new();
    public SearchMetrics Metrics { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class SearchParameters
{
    public int MaxResults { get; set; } = 10;
    public double MinRelevanceScore { get; set; } = 0.5;
    public List<string> DocumentTypes { get; set; } = new();
    public List<string> Tags { get; set; } = new();
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public List<string> Collections { get; set; } = new();
    public bool IncludeMetadata { get; set; } = true;
    public bool IncludeContent { get; set; } = false;
    public string SortBy { get; set; } = "relevance"; // relevance, date, title, etc.
    public string SortOrder { get; set; } = "desc"; // asc, desc
    public Dictionary<string, object> Filters { get; set; } = new();
}

public class SearchResult
{
    public Guid DocumentId { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public Guid ChunkId { get; set; }
    public int ChunkIndex { get; set; }
    public string Content { get; set; } = string.Empty;
    public double RelevanceScore { get; set; }
    public List<string> MatchedTerms { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
    public string? Summary { get; set; }
    public List<string> Keywords { get; set; } = new();
    public DateTime? DocumentDate { get; set; }
    public string? Language { get; set; }
}

public class SearchMetrics
{
    public TimeSpan SearchTime { get; set; }
    public int TotalResults { get; set; }
    public int ReturnedResults { get; set; }
    public double AverageRelevanceScore { get; set; }
    public double SearchCost { get; set; }
    public int TokenUsage { get; set; }
    public Dictionary<string, object> PerformanceMetrics { get; set; } = new();
}

public class KnowledgeIndex
{
    public Guid Id { get; set; }
    public Guid KnowledgeStoreId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // vector, fulltext, hybrid
    public IndexStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdated { get; set; }
    public DateTime? LastRebuilt { get; set; }
    public IndexStatistics Statistics { get; set; } = new();
    public IndexConfiguration Configuration { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class IndexStatistics
{
    public int TotalDocuments { get; set; }
    public int TotalChunks { get; set; }
    public int TotalTokens { get; set; }
    public long TotalSize { get; set; }
    public DateTime LastIndexed { get; set; }
    public TimeSpan IndexingTime { get; set; }
    public double IndexingCost { get; set; }
    public Dictionary<string, object> PerformanceMetrics { get; set; } = new();
}

public class IndexConfiguration
{
    public string IndexingStrategy { get; set; } = string.Empty; // incremental, full, hybrid
    public bool EnableAutoIndexing { get; set; } = true;
    public TimeSpan AutoIndexingInterval { get; set; } = TimeSpan.FromHours(1);
    public int MaxConcurrentIndexing { get; set; } = 5;
    public bool EnableCompression { get; set; } = true;
    public Dictionary<string, object> AdvancedSettings { get; set; } = new();
}

public enum KnowledgeStoreStatus
{
    Active,
    Inactive,
    Maintenance,
    Archived,
    Deleted
}

public enum KnowledgeStoreType
{
    General,
    Technical,
    Legal,
    Medical,
    Financial,
    Educational,
    Custom
}

public enum DocumentStatus
{
    Uploaded,
    Processing,
    Processed,
    Indexed,
    Failed,
    Deleted
}

public enum SearchType
{
    FullText,
    Vector,
    Hybrid,
    Semantic,
    Metadata
}

public enum IndexStatus
{
    Creating,
    Active,
    Updating,
    Rebuilding,
    Failed,
    Inactive
}

// Knowledge Store Management Entities
public class KnowledgeStorePermission
{
    public Guid Id { get; set; }
    public Guid KnowledgeStoreId { get; set; }
    public Guid UserId { get; set; }
    public string TenantCode { get; set; } = string.Empty;
    public List<string> Permissions { get; set; } = new(); // read, write, delete, admin
    public DateTime GrantedAt { get; set; }
    public Guid GrantedBy { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class KnowledgeStoreAudit
{
    public Guid Id { get; set; }
    public Guid KnowledgeStoreId { get; set; }
    public string Action { get; set; } = string.Empty; // create, read, update, delete, search, etc.
    public string TenantCode { get; set; } = string.Empty;
    public Guid PerformedBy { get; set; }
    public DateTime PerformedAt { get; set; }
    public string? ResourceId { get; set; }
    public string? ResourceType { get; set; }
    public Dictionary<string, object> Details { get; set; } = new();
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
}
