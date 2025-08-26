using AssistantDemo.Core.Entities;

namespace AssistantDemo.Knowledge.Interfaces;

public interface ISearchService
{
    Task<KnowledgeSearch> SearchAsync(Guid storeId, SearchRequest request, string tenantCode, Guid userId);
    Task<List<SearchResult>> SearchByVectorAsync(Guid storeId, List<double> queryVector, SearchParameters parameters, string tenantCode);
    Task<List<SearchResult>> SearchByTextAsync(Guid storeId, string query, SearchParameters parameters, string tenantCode);
    Task<List<SearchResult>> SearchByMetadataAsync(Guid storeId, Dictionary<string, object> filters, SearchParameters parameters, string tenantCode);
    Task<List<SearchResult>> HybridSearchAsync(Guid storeId, string query, List<double> queryVector, SearchParameters parameters, string tenantCode);
    
    Task<SearchMetrics> GetSearchMetricsAsync(Guid storeId, string tenantCode, DateTime? fromDate = null, DateTime? toDate = null);
    Task<List<string>> GetSearchSuggestionsAsync(Guid storeId, string partialQuery, string tenantCode, int limit = 10);
    Task<List<string>> GetPopularSearchesAsync(Guid storeId, string tenantCode, int limit = 10);
}

public interface ISearchIndexService
{
    Task<bool> IndexDocumentAsync(KnowledgeDocument document, string tenantCode);
    Task<bool> RemoveDocumentFromIndexAsync(Guid documentId, string tenantCode);
    Task<bool> UpdateDocumentIndexAsync(KnowledgeDocument document, string tenantCode);
    Task<bool> RebuildIndexAsync(Guid storeId, string tenantCode);
    Task<IndexStatus> GetIndexStatusAsync(Guid storeId, string tenantCode);
}

