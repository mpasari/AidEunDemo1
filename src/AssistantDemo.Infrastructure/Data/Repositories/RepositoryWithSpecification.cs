using Microsoft.EntityFrameworkCore;
using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.Infrastructure.Data.Repositories;

public class RepositoryWithSpecification<T> : Repository<T>, IRepositoryWithSpecification<T> where T : class
{
    private readonly ISpecificationEvaluator<T> _specificationEvaluator;

    public RepositoryWithSpecification(ApplicationDbContext context, ISpecificationEvaluator<T> specificationEvaluator) 
        : base(context)
    {
        _specificationEvaluator = specificationEvaluator;
    }

    public async Task<T?> GetBySpecAsync(IQuerySpecification<T> spec, CancellationToken cancellationToken = default)
    {
        var query = _specificationEvaluator.GetQuery(_dbSet.AsQueryable(), spec);
        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<T>> GetAllBySpecAsync(IQuerySpecification<T> spec, CancellationToken cancellationToken = default)
    {
        var query = _specificationEvaluator.GetQuery(_dbSet.AsQueryable(), spec);
        return await query.ToListAsync(cancellationToken);
    }

    public async Task<int> CountBySpecAsync(IQuerySpecification<T> spec, CancellationToken cancellationToken = default)
    {
        var query = _specificationEvaluator.GetQuery(_dbSet.AsQueryable(), spec);
        return await query.CountAsync(cancellationToken);
    }

    public async Task<bool> ExistsBySpecAsync(IQuerySpecification<T> spec, CancellationToken cancellationToken = default)
    {
        var query = _specificationEvaluator.GetQuery(_dbSet.AsQueryable(), spec);
        return await query.AnyAsync(cancellationToken);
    }
}
