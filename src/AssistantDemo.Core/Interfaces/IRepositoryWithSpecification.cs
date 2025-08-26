using System.Linq.Expressions;

namespace AssistantDemo.Core.Interfaces;

public interface IRepositoryWithSpecification<T> : IRepository<T> where T : class
{
    Task<T?> GetBySpecAsync(IQuerySpecification<T> spec, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllBySpecAsync(IQuerySpecification<T> spec, CancellationToken cancellationToken = default);
    Task<int> CountBySpecAsync(IQuerySpecification<T> spec, CancellationToken cancellationToken = default);
    Task<bool> ExistsBySpecAsync(IQuerySpecification<T> spec, CancellationToken cancellationToken = default);
}
