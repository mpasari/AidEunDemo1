using Microsoft.EntityFrameworkCore;
using AssistantDemo.Core.Entities;
using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.Infrastructure.Data.Repositories;

public class KnowledgeStoreRepository : Repository<KnowledgeStore>, IKnowledgeStoreRepository
{
    public KnowledgeStoreRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<KnowledgeStore>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ks => ks.Documents)
            .Include(ks => ks.DocumentCollections)
            .Where(ks => ks.TenantId == tenantId && !ks.IsDeleted)
            .OrderBy(ks => ks.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<KnowledgeStore>> GetByTypeAsync(string type, CancellationToken cancellationToken = default)
    {
        // Parse the string to enum value
        if (!Enum.TryParse<KnowledgeStoreType>(type, true, out var storeType))
        {
            return Enumerable.Empty<KnowledgeStore>();
        }
        
        return await _dbSet
            .Include(ks => ks.Documents)
            .Include(ks => ks.DocumentCollections)
            .Where(ks => ks.Type == storeType && !ks.IsDeleted)
            .OrderBy(ks => ks.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<KnowledgeStore?> GetByNameAsync(string name, Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ks => ks.Documents)
            .Include(ks => ks.DocumentCollections)
            .FirstOrDefaultAsync(ks => ks.Name == name && ks.TenantId == tenantId && !ks.IsDeleted, cancellationToken);
    }

    public async Task<IEnumerable<KnowledgeStore>> SearchKnowledgeStoresAsync(string searchTerm, Guid tenantId, CancellationToken cancellationToken = default)
    {
        var normalizedSearchTerm = searchTerm.ToLowerInvariant();
        
        return await _dbSet
            .Include(ks => ks.Documents)
            .Include(ks => ks.DocumentCollections)
            .Where(ks => ks.TenantId == tenantId && !ks.IsDeleted && (
                ks.Name.ToLower().Contains(normalizedSearchTerm) ||
                ks.Description.ToLower().Contains(normalizedSearchTerm) ||
                ks.Type.ToString().ToLower().Contains(normalizedSearchTerm)
            ))
            .OrderBy(ks => ks.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<long> GetDocumentCountAsync(Guid knowledgeStoreId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(ks => ks.Id == knowledgeStoreId && !ks.IsDeleted)
            .SelectMany(ks => ks.Documents)
            .Where(d => !d.IsDeleted)
            .LongCountAsync(cancellationToken);
    }

    public async Task<IEnumerable<KnowledgeStore>> GetActiveKnowledgeStoresAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ks => ks.Documents)
            .Include(ks => ks.DocumentCollections)
            .Where(ks => ks.TenantId == tenantId && ks.IsActive && !ks.IsDeleted)
            .OrderBy(ks => ks.Name)
            .ToListAsync(cancellationToken);
    }
}
