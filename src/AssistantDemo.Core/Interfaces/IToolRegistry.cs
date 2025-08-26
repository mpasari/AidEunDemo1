namespace AssistantDemo.Core.Interfaces;

public interface IToolRegistry
{
    // Tool registration and discovery
    Task<bool> RegisterToolAsync(ITool tool, CancellationToken cancellationToken = default);
    Task<bool> UnregisterToolAsync(Guid toolId, CancellationToken cancellationToken = default);
    Task<ITool?> GetToolAsync(Guid toolId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetAllToolsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetToolsByTypeAsync(string type, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetToolsByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    
    // Tool search and filtering
    Task<IEnumerable<ITool>> SearchToolsAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetToolsByCategoryAsync(string category, CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetPublicToolsAsync(CancellationToken cancellationToken = default);
    
    // Tool lifecycle management
    Task<bool> ActivateToolAsync(Guid toolId, CancellationToken cancellationToken = default);
    Task<bool> DeactivateToolAsync(Guid toolId, CancellationToken cancellationToken = default);
    Task<bool> UpdateToolAsync(ITool tool, CancellationToken cancellationToken = default);
    
    // Tool health monitoring
    Task<IEnumerable<IToolStatus>> GetToolStatusesAsync(CancellationToken cancellationToken = default);
    Task<IToolStatus?> GetToolStatusAsync(Guid toolId, CancellationToken cancellationToken = default);
    Task<bool> IsToolHealthyAsync(Guid toolId, CancellationToken cancellationToken = default);
    
    // Tool marketplace features
    Task<IEnumerable<ITool>> GetFeaturedToolsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ITool>> GetPopularToolsAsync(CancellationToken cancellationToken = default);
    Task<bool> RateToolAsync(Guid toolId, int rating, string? comment = null, CancellationToken cancellationToken = default);
}
