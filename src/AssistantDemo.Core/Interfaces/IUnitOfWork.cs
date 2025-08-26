namespace AssistantDemo.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    // Repository access
    IRepository<T> Repository<T>() where T : class;
    
    // Transaction management
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    
    // Save changes
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    int SaveChanges();
    
    // Health check
    Task<bool> CanConnectAsync(CancellationToken cancellationToken = default);
}
