namespace AssistantDemo.Core.Interfaces;

public interface IToolMarketplace
{
    // Tool discovery
    Task<IEnumerable<ITool>> DiscoverToolsAsync(ToolDiscoveryOptions options, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetTrendingToolsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetNewToolsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetToolsByCategoryAsync(string category, CancellationToken cancellationToken = default);
    
    // Tool search and filtering
    Task<IEnumerable<ITool>> SearchToolsAsync(string searchTerm, ToolSearchOptions options, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetToolsByTagsAsync(IEnumerable<string> tags, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetToolsByRatingAsync(int minRating, CancellationToken cancellationToken = default);
    
    // Tool information
    Task<ToolDetails?> GetToolDetailsAsync(Guid toolId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ToolReview>> GetToolReviewsAsync(Guid toolId, CancellationToken cancellationToken = default);
    Task<ToolStatistics> GetToolStatisticsAsync(Guid toolId, CancellationToken cancellationToken = default);
    
    // Tool interaction
    Task<bool> InstallToolAsync(Guid toolId, Guid tenantId, CancellationToken cancellationToken = default);
    Task<bool> UninstallToolAsync(Guid toolId, Guid tenantId, CancellationToken cancellationToken = default);
    Task<bool> RateToolAsync(Guid toolId, Guid userId, int rating, string? comment, CancellationToken cancellationToken = default);
    Task<bool> FavoriteToolAsync(Guid toolId, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> UnfavoriteToolAsync(Guid toolId, Guid userId, CancellationToken cancellationToken = default);
    
    // User preferences
    Task<IEnumerable<ITool>> GetFavoriteToolsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetInstalledToolsAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetRecommendedToolsAsync(Guid userId, CancellationToken cancellationToken = default);
    
    // Marketplace management
    Task<bool> PublishToolAsync(Guid toolId, CancellationToken cancellationToken = default);
    Task<bool> UnpublishToolAsync(Guid toolId, CancellationToken cancellationToken = default);
    Task<bool> FeatureToolAsync(Guid toolId, CancellationToken cancellationToken = default);
    Task<bool> UnfeatureToolAsync(Guid toolId, CancellationToken cancellationToken = default);
}

public interface ToolDiscoveryOptions
{
    int Page { get; set; }
    int PageSize { get; set; }
    string? Category { get; set; }
    string? Type { get; set; }
    int? MinRating { get; set; }
    bool IncludeFree { get; set; }
    bool IncludePaid { get; set; }
    string? SortBy { get; set; } // popularity, rating, date, name
    bool SortDescending { get; set; }
}

public interface ToolSearchOptions
{
    int Page { get; set; }
    int PageSize { get; set; }
    string? Category { get; set; }
    string? Type { get; set; }
    int? MinRating { get; set; }
    decimal? MaxPrice { get; set; }
    bool IncludeDeprecated { get; set; }
    string? SortBy { get; set; }
    bool SortDescending { get; set; }
}

public interface ToolDetails
{
    ITool Tool { get; }
    ToolStatistics Statistics { get; }
    IEnumerable<ToolReview> Reviews { get; }
    IEnumerable<string> Screenshots { get; }
    string? Documentation { get; }
    string? Website { get; }
    string? SupportUrl { get; }
    Dictionary<string, object> Metadata { get; }
}

public interface ToolReview
{
    Guid Id { get; }
    Guid ToolId { get; }
    Guid UserId { get; }
    string UserName { get; }
    int Rating { get; }
    string? Comment { get; }
    DateTime CreatedAt { get; }
    bool IsVerified { get; }
}

public interface ToolStatistics
{
    int TotalDownloads { get; }
    int TotalRatings { get; }
    decimal AverageRating { get; }
    int FiveStarRatings { get; }
    int FourStarRatings { get; }
    int ThreeStarRatings { get; }
    int TwoStarRatings { get; }
    int OneStarRatings { get; }
    int TotalReviews { get; }
    DateTime LastUpdated { get; }
}
