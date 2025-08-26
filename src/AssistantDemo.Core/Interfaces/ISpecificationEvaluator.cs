using System.Linq.Expressions;

namespace AssistantDemo.Core.Interfaces;

public interface ISpecificationEvaluator<T> where T : class
{
    IQueryable<T> GetQuery(IQueryable<T> inputQuery, IQuerySpecification<T> spec);
}
