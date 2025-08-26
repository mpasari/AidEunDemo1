using Microsoft.EntityFrameworkCore;
using AssistantDemo.Core.Interfaces;
using System.Linq.Expressions;

namespace AssistantDemo.Infrastructure.Data;

public class SpecificationEvaluator<T> : ISpecificationEvaluator<T> where T : class
{
    public IQueryable<T> GetQuery(IQueryable<T> inputQuery, IQuerySpecification<T> spec)
    {
        var query = inputQuery;

        // Apply criteria
        if (spec.Criteria != null)
        {
            query = query.Where(spec.Criteria);
        }

        // Apply includes
        query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));

        // Apply ordering
        if (spec.OrderBy.Any())
        {
            query = spec.OrderBy.Aggregate(query, (current, orderBy) => current.OrderBy(orderBy));
        }

        if (spec.OrderByDescending.Any())
        {
            query = spec.OrderByDescending.Aggregate(query, (current, orderByDesc) => current.OrderByDescending(orderByDesc));
        }

        // Apply paging
        if (spec.IsPagingEnabled)
        {
            if (spec.Skip.HasValue)
                query = query.Skip(spec.Skip.Value);
            if (spec.Take.HasValue)
                query = query.Take(spec.Take.Value);
        }

        // Apply tracking
        if (spec.IsTrackingDisabled)
        {
            query = query.AsNoTracking();
        }

        return query;
    }
}
