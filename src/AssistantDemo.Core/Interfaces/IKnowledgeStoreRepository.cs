using AssistantDemo.Core.Entities;

namespace AssistantDemo.Core.Interfaces;

public interface IKnowledgeStoreRepository : IRepository<KnowledgeStore>
{
    Task<IEnumerable<KnowledgeStore>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<IEnumerable<KnowledgeStore>> GetByTypeAsync(string type, CancellationToken cancellationToken = default);
    Task<KnowledgeStore?> GetByNameAsync(string name, Guid tenantId, CancellationToken cancellationToken = default);
    Task<IEnumerable<KnowledgeStore>> SearchKnowledgeStoresAsync(string searchTerm, Guid tenantId, CancellationToken cancellationToken = default);
    Task<long> GetDocumentCountAsync(Guid knowledgeStoreId, CancellationToken cancellationToken = default);
    Task<IEnumerable<KnowledgeStore>> GetActiveKnowledgeStoresAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
