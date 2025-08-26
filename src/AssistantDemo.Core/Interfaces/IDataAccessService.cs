using System.Linq.Expressions;

namespace AssistantDemo.Core.Interfaces;

public interface IDataAccessService
{
    // Generic repository access
    IRepository<T> Repository<T>() where T : class;
    
    // Specialized repository access
    IUserRepository UserRepository { get; }
    IConversationRepository ConversationRepository { get; }
    IKnowledgeStoreRepository KnowledgeStoreRepository { get; }
    
    // Transaction management
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    
    // Save changes
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    int SaveChanges();
    
    // Health check
    Task<bool> CanConnectAsync(CancellationToken cancellationToken = default);
    
    // Bulk operations
    Task BulkInsertAsync<T>(IEnumerable<T> entities, CancellationToken cancellationToken = default) where T : class;
    Task BulkUpdateAsync<T>(IEnumerable<T> entities, CancellationToken cancellationToken = default) where T : class;
    Task BulkDeleteAsync<T>(IEnumerable<T> entities, CancellationToken cancellationToken = default) where T : class;
}
