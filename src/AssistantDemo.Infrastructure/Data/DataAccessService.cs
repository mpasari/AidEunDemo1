using Microsoft.EntityFrameworkCore;
using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.Infrastructure.Data;

public class DataAccessService : IDataAccessService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;
    private readonly IConversationRepository _conversationRepository;
    private readonly IKnowledgeStoreRepository _knowledgeStoreRepository;

    public DataAccessService(
        IUnitOfWork unitOfWork,
        IUserRepository userRepository,
        IConversationRepository conversationRepository,
        IKnowledgeStoreRepository knowledgeStoreRepository)
    {
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
        _conversationRepository = conversationRepository;
        _knowledgeStoreRepository = knowledgeStoreRepository;
    }

    public IRepository<T> Repository<T>() where T : class
    {
        return _unitOfWork.Repository<T>();
    }

    public IUserRepository UserRepository => _userRepository;
    public IConversationRepository ConversationRepository => _conversationRepository;
    public IKnowledgeStoreRepository KnowledgeStoreRepository => _knowledgeStoreRepository;

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        await _unitOfWork.CommitTransactionAsync(cancellationToken);
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        await _unitOfWork.RollbackTransactionAsync(cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public int SaveChanges()
    {
        return _unitOfWork.SaveChanges();
    }

    public async Task<bool> CanConnectAsync(CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.CanConnectAsync(cancellationToken);
    }

    public async Task BulkInsertAsync<T>(IEnumerable<T> entities, CancellationToken cancellationToken = default) where T : class
    {
        var repository = Repository<T>();
        await repository.AddRangeAsync(entities, cancellationToken);
        await SaveChangesAsync(cancellationToken);
    }

    public async Task BulkUpdateAsync<T>(IEnumerable<T> entities, CancellationToken cancellationToken = default) where T : class
    {
        var repository = Repository<T>();
        await repository.UpdateRangeAsync(entities, cancellationToken);
        await SaveChangesAsync(cancellationToken);
    }

    public async Task BulkDeleteAsync<T>(IEnumerable<T> entities, CancellationToken cancellationToken = default) where T : class
    {
        var repository = Repository<T>();
        await repository.DeleteRangeAsync(entities, cancellationToken);
        await SaveChangesAsync(cancellationToken);
    }
}
