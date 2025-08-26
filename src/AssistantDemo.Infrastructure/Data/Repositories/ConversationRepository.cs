using Microsoft.EntityFrameworkCore;
using AssistantDemo.Core.Entities;
using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.Infrastructure.Data.Repositories;

public class ConversationRepository : Repository<Conversation>, IConversationRepository
{
    public ConversationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Conversation>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.Messages.OrderByDescending(m => m.CreatedAt).Take(1))
            .Include(c => c.KnowledgeStore)
            .Where(c => c.UserId == userId && !c.IsDeleted)
            .OrderByDescending(c => c.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Conversation>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.User)
            .Include(c => c.Messages.OrderByDescending(m => m.CreatedAt).Take(1))
            .Include(c => c.KnowledgeStore)
            .Where(c => c.User.TenantId == tenantId && !c.IsDeleted)
            .OrderByDescending(c => c.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Conversation>> GetPinnedConversationsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.Messages.OrderByDescending(m => m.CreatedAt).Take(1))
            .Include(c => c.KnowledgeStore)
            .Where(c => c.UserId == userId && c.IsPinned && !c.IsDeleted)
            .OrderByDescending(c => c.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Conversation>> GetFavoriteConversationsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.Messages.OrderByDescending(m => m.CreatedAt).Take(1))
            .Include(c => c.KnowledgeStore)
            .Where(c => c.UserId == userId && c.IsFavorite && !c.IsDeleted)
            .OrderByDescending(c => c.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Conversation>> GetArchivedConversationsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.Messages.OrderByDescending(m => m.CreatedAt).Take(1))
            .Include(c => c.KnowledgeStore)
            .Where(c => c.UserId == userId && c.IsArchived && !c.IsDeleted)
            .OrderByDescending(c => c.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Conversation>> GetByFolderAsync(Guid folderId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.Messages.OrderByDescending(m => m.CreatedAt).Take(1))
            .Include(c => c.KnowledgeStore)
            .Where(c => c.FolderId == folderId && !c.IsDeleted)
            .OrderByDescending(c => c.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Conversation>> SearchConversationsAsync(string searchTerm, Guid userId, CancellationToken cancellationToken = default)
    {
        var normalizedSearchTerm = searchTerm.ToLowerInvariant();
        
        return await _dbSet
            .Include(c => c.Messages.OrderByDescending(m => m.CreatedAt).Take(1))
            .Include(c => c.KnowledgeStore)
            .Where(c => c.UserId == userId && !c.IsDeleted && (
                c.Title.ToLower().Contains(normalizedSearchTerm) ||
                c.Messages.Any(m => m.Content.ToLower().Contains(normalizedSearchTerm))
            ))
            .OrderByDescending(c => c.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<long> GetConversationCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.UserId == userId && !c.IsDeleted)
            .LongCountAsync(cancellationToken);
    }
}
