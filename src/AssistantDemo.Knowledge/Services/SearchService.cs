using AssistantDemo.Core.Entities;
using AssistantDemo.Knowledge.Interfaces;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.Knowledge.Services;

public class SearchService : ISearchService
{
    private readonly ILogger<SearchService> _logger;
    private readonly IVectorDatabaseService _vectorDatabaseService;
    private readonly IEmbeddingService _embeddingService;
    
    public SearchService(
        ILogger<SearchService> logger,
        IVectorDatabaseService vectorDatabaseService,
        IEmbeddingService embeddingService)
    {
        _logger = logger;
        _vectorDatabaseService = vectorDatabaseService;
        _embeddingService = embeddingService;
    }
    
    public async Task<KnowledgeSearch> SearchAsync(Guid storeId, SearchRequest request, string tenantCode, Guid userId)
    {
        var startTime = DateTime.UtcNow;
        
        try
        {
            _logger.LogInformation("Starting search in store {StoreId} for query: {Query}", storeId, request.Query);
            
            List<SearchResult> results = new();
            
            switch (request.Type)
            {
                case SearchType.Vector:
                    var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(request.Query);
                    results = await SearchByVectorAsync(storeId, queryEmbedding, request.Parameters, tenantCode);
                    break;
                    
                case SearchType.FullText:
                    results = await SearchByTextAsync(storeId, request.Query, request.Parameters, tenantCode);
                    break;
                    
                case SearchType.Hybrid:
                    var hybridEmbedding = await _embeddingService.GenerateEmbeddingAsync(request.Query);
                    results = await HybridSearchAsync(storeId, request.Query, hybridEmbedding, request.Parameters, tenantCode);
                    break;
                    
                case SearchType.Metadata:
                    var filters = ParseMetadataFilters(request.Query);
                    results = await SearchByMetadataAsync(storeId, filters, request.Parameters, tenantCode);
                    break;
                    
                default:
                    // Default to hybrid search
                    var defaultEmbedding = await _embeddingService.GenerateEmbeddingAsync(request.Query);
                    results = await HybridSearchAsync(storeId, request.Query, defaultEmbedding, request.Parameters, tenantCode);
                    break;
            }
            
            var searchTime = DateTime.UtcNow - startTime;
            
            var search = new KnowledgeSearch
            {
                Id = Guid.NewGuid(),
                KnowledgeStoreId = storeId,
                Query = request.Query,
                TenantCode = tenantCode,
                SearchedBy = userId,
                SearchedAt = DateTime.UtcNow,
                Type = request.Type,
                Parameters = request.Parameters,
                Results = results,
                Metrics = new SearchMetrics
                {
                    SearchTime = searchTime,
                    TotalResults = results.Count,
                    ReturnedResults = Math.Min(results.Count, request.Parameters.MaxResults),
                    AverageRelevanceScore = results.Any() ? results.Average(r => r.RelevanceScore) : 0.0,
                    SearchCost = 0.0, // Would be calculated based on token usage
                    TokenUsage = 0, // Would be calculated based on actual usage
                    PerformanceMetrics = new Dictionary<string, object>
                    {
                        ["searchType"] = request.Type.ToString(),
                        ["queryLength"] = request.Query.Length,
                        ["filtersApplied"] = request.Parameters.Tags.Count + request.Parameters.Collections.Count
                    }
                },
                Metadata = request.Metadata
            };
            
            _logger.LogInformation("Search completed in {SearchTime}ms with {ResultCount} results", 
                searchTime.TotalMilliseconds, results.Count);
            
            return search;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Search failed for store {StoreId} with query: {Query}", storeId, request.Query);
            
            return new KnowledgeSearch
            {
                Id = Guid.NewGuid(),
                KnowledgeStoreId = storeId,
                Query = request.Query,
                TenantCode = tenantCode,
                SearchedBy = userId,
                SearchedAt = DateTime.UtcNow,
                Type = request.Type,
                Parameters = request.Parameters,
                Results = new List<SearchResult>(),
                Metrics = new SearchMetrics
                {
                    SearchTime = DateTime.UtcNow - startTime,
                    TotalResults = 0,
                    ReturnedResults = 0,
                    AverageRelevanceScore = 0.0,
                    SearchCost = 0.0,
                    TokenUsage = 0,
                    PerformanceMetrics = new Dictionary<string, object>()
                },
                Metadata = new Dictionary<string, object>
                {
                    ["error"] = ex.Message
                }
            };
        }
    }
    
    public async Task<List<SearchResult>> SearchByVectorAsync(Guid storeId, List<double> queryVector, SearchParameters parameters, string tenantCode)
    {
        try
        {
            var collectionName = $"store_{storeId}";
            var vectorResults = await _vectorDatabaseService.SearchVectorsAsync(
                collectionName, queryVector, parameters.MaxResults, parameters.MinRelevanceScore);
            
            var results = new List<SearchResult>();
            
            foreach (var vectorResult in vectorResults)
            {
                var result = new SearchResult
                {
                    DocumentId = Guid.Parse(vectorResult.Metadata.GetValueOrDefault("documentId", "").ToString() ?? ""),
                    DocumentName = vectorResult.Metadata.GetValueOrDefault("documentName", "").ToString() ?? "",
                    ChunkId = Guid.Parse(vectorResult.Id),
                    ChunkIndex = int.Parse(vectorResult.Metadata.GetValueOrDefault("chunkIndex", "0").ToString() ?? "0"),
                    Content = vectorResult.Metadata.GetValueOrDefault("content", "").ToString() ?? "",
                    RelevanceScore = vectorResult.Score ?? 0.0,
                    MatchedTerms = ExtractMatchedTerms(queryVector, vectorResult.Vector),
                    Metadata = vectorResult.Metadata,
                    Summary = vectorResult.Metadata.GetValueOrDefault("summary", "").ToString(),
                    Keywords = ParseKeywords(vectorResult.Metadata.GetValueOrDefault("keywords", "").ToString() ?? ""),
                    DocumentDate = ParseDate(vectorResult.Metadata.GetValueOrDefault("documentDate", "").ToString() ?? ""),
                    Language = vectorResult.Metadata.GetValueOrDefault("language", "").ToString()
                };
                
                results.Add(result);
            }
            
            return results.OrderByDescending(r => r.RelevanceScore).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Vector search failed for store {StoreId}", storeId);
            return new List<SearchResult>();
        }
    }
    
    public async Task<List<SearchResult>> SearchByTextAsync(Guid storeId, string query, SearchParameters parameters, string tenantCode)
    {
        try
        {
            // This would typically integrate with Elasticsearch or similar full-text search engine
            // For now, return empty results as placeholder
            _logger.LogWarning("Full-text search not yet implemented for store {StoreId}", storeId);
            
            return new List<SearchResult>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Full-text search failed for store {StoreId}", storeId);
            return new List<SearchResult>();
        }
    }
    
    public async Task<List<SearchResult>> SearchByMetadataAsync(Guid storeId, Dictionary<string, object> filters, SearchParameters parameters, string tenantCode)
    {
        try
        {
            var collectionName = $"store_{storeId}";
            var metadataResults = await _vectorDatabaseService.SearchVectorsByMetadataAsync(
                collectionName, filters, parameters.MaxResults);
            
            var results = new List<SearchResult>();
            
            foreach (var metadataResult in metadataResults)
            {
                var result = new SearchResult
                {
                    DocumentId = Guid.Parse(metadataResult.Metadata.GetValueOrDefault("documentId", "").ToString() ?? ""),
                    DocumentName = metadataResult.Metadata.GetValueOrDefault("documentName", "").ToString() ?? "",
                    ChunkId = Guid.Parse(metadataResult.Id),
                    ChunkIndex = int.Parse(metadataResult.Metadata.GetValueOrDefault("chunkIndex", "0").ToString() ?? "0"),
                    Content = metadataResult.Metadata.GetValueOrDefault("content", "").ToString() ?? "",
                    RelevanceScore = metadataResult.Score ?? 1.0, // Metadata search doesn't have relevance scores
                    MatchedTerms = new List<string>(),
                    Metadata = metadataResult.Metadata,
                    Summary = metadataResult.Metadata.GetValueOrDefault("summary", "").ToString(),
                    Keywords = ParseKeywords(metadataResult.Metadata.GetValueOrDefault("keywords", "").ToString() ?? ""),
                    DocumentDate = ParseDate(metadataResult.Metadata.GetValueOrDefault("documentDate", "").ToString() ?? ""),
                    Language = metadataResult.Metadata.GetValueOrDefault("language", "").ToString()
                };
                
                results.Add(result);
            }
            
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Metadata search failed for store {StoreId}", storeId);
            return new List<SearchResult>();
        }
    }
    
    public async Task<List<SearchResult>> HybridSearchAsync(Guid storeId, string query, List<double> queryVector, SearchParameters parameters, string tenantCode)
    {
        try
        {
            // Perform both vector and text search
            var vectorResults = await SearchByVectorAsync(storeId, queryVector, parameters, tenantCode);
            var textResults = await SearchByTextAsync(storeId, query, parameters, tenantCode);
            
            // Combine and rank results
            var allResults = new List<SearchResult>();
            
            // Add vector results with their scores
            foreach (var result in vectorResults)
            {
                result.RelevanceScore *= 0.7; // Vector search weight
                allResults.Add(result);
            }
            
            // Add text results with adjusted scores
            foreach (var result in textResults)
            {
                result.RelevanceScore *= 0.3; // Text search weight
                allResults.Add(result);
            }
            
            // Remove duplicates and merge scores for same documents
            var mergedResults = MergeDuplicateResults(allResults);
            
            // Sort by relevance score and apply limit
            return mergedResults
                .OrderByDescending(r => r.RelevanceScore)
                .Take(parameters.MaxResults)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Hybrid search failed for store {StoreId}", storeId);
            return new List<SearchResult>();
        }
    }
    
    public async Task<SearchMetrics> GetSearchMetricsAsync(Guid storeId, string tenantCode, DateTime? fromDate = null, DateTime? toDate = null)
    {
        // This would typically query the database for search history
        // For now, return placeholder metrics
        return new SearchMetrics
        {
            SearchTime = TimeSpan.Zero,
            TotalResults = 0,
            ReturnedResults = 0,
            AverageRelevanceScore = 0.0,
            SearchCost = 0.0,
            TokenUsage = 0,
            PerformanceMetrics = new Dictionary<string, object>()
        };
    }
    
    public async Task<List<string>> GetSearchSuggestionsAsync(Guid storeId, string partialQuery, string tenantCode, int limit = 10)
    {
        // This would typically query a search suggestion index
        // For now, return placeholder suggestions
        return new List<string>();
    }
    
    public async Task<List<string>> GetPopularSearchesAsync(Guid storeId, string tenantCode, int limit = 10)
    {
        // This would typically query search history for popular queries
        // For now, return placeholder popular searches
        return new List<string>();
    }
    
    private Dictionary<string, object> ParseMetadataFilters(string query)
    {
        var filters = new Dictionary<string, object>();
        
        // Simple parsing - in production, you'd want more sophisticated parsing
        if (query.Contains("language:"))
        {
            var languageMatch = System.Text.RegularExpressions.Regex.Match(query, @"language:(\w+)");
            if (languageMatch.Success)
            {
                filters["language"] = languageMatch.Groups[1].Value;
            }
        }
        
        if (query.Contains("type:"))
        {
            var typeMatch = System.Text.RegularExpressions.Regex.Match(query, @"type:(\w+)");
            if (typeMatch.Success)
            {
                filters["documentType"] = typeMatch.Groups[1].Value;
            }
        }
        
        return filters;
    }
    
    private List<string> ExtractMatchedTerms(List<double> queryVector, List<double> resultVector)
    {
        // This would analyze which terms contributed to the similarity
        // For now, return empty list as placeholder
        return new List<string>();
    }
    
    private List<string> ParseKeywords(string keywordsString)
    {
        if (string.IsNullOrEmpty(keywordsString))
            return new List<string>();
        
        return keywordsString.Split(',', ';', ' ')
            .Select(k => k.Trim())
            .Where(k => !string.IsNullOrEmpty(k))
            .ToList();
    }
    
    private DateTime? ParseDate(string dateString)
    {
        if (DateTime.TryParse(dateString, out var date))
            return date;
        
        return null;
    }
    
    private List<SearchResult> MergeDuplicateResults(List<SearchResult> results)
    {
        var merged = new Dictionary<Guid, SearchResult>();
        
        foreach (var result in results)
        {
            if (merged.TryGetValue(result.DocumentId, out var existing))
            {
                // Merge scores and take the best chunk
                existing.RelevanceScore = Math.Max(existing.RelevanceScore, result.RelevanceScore);
                if (result.RelevanceScore > existing.RelevanceScore)
                {
                    existing.ChunkId = result.ChunkId;
                    existing.ChunkIndex = result.ChunkIndex;
                    existing.Content = result.Content;
                }
            }
            else
            {
                merged[result.DocumentId] = result;
            }
        }
        
        return merged.Values.ToList();
    }
}

