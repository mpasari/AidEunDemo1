using AssistantDemo.Core.Entities;

namespace AssistantDemo.Core.Interfaces;

public interface IConversationRepository : IRepository<Conversation>
{
    Task<IEnumerable<Conversation>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Conversation>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Conversation>> GetPinnedConversationsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Conversation>> GetFavoriteConversationsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Conversation>> GetArchivedConversationsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Conversation>> GetByFolderAsync(Guid folderId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Conversation>> SearchConversationsAsync(string searchTerm, Guid userId, CancellationToken cancellationToken = default);
    Task<long> GetConversationCountAsync(Guid userId, CancellationToken cancellationToken = default);
}
