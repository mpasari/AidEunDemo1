using AssistantDemo.Core;
using AssistantDemo.Core.Entities;
using System.Linq.Expressions;

namespace AssistantDemo.Core.Specifications;

public class ActiveUsersSpecification : QuerySpecification<User>
{
    public ActiveUsersSpecification()
    {
        AddCriteria(u => u.IsActive);
        AddInclude(u => u.Tenant);
        AddInclude(u => u.UserRoles);
        AddOrderBy(u => u.Username);
    }
}

public class UsersByTenantSpecification : QuerySpecification<User>
{
    public UsersByTenantSpecification(Guid tenantId)
    {
        AddCriteria(u => u.Tenant.Id == tenantId);
        AddInclude(u => u.UserRoles);
        AddOrderBy(u => u.Username);
    }
}

public class UsersByRoleSpecification : QuerySpecification<User>
{
    public UsersByRoleSpecification(Guid roleId)
    {
        AddCriteria(u => u.UserRoles.Any(ur => ur.RoleId == roleId));
        AddInclude(u => u.Tenant);
        AddInclude(u => u.UserRoles);
        AddOrderBy(u => u.Username);
    }
}

public class UserSearchSpecification : QuerySpecification<User>
{
    public UserSearchSpecification(string searchTerm, int pageNumber, int pageSize)
    {
        var normalizedSearchTerm = searchTerm.ToLowerInvariant();
        AddCriteria(u => 
            u.Username.ToLower().Contains(normalizedSearchTerm) ||
            u.Email.ToLower().Contains(normalizedSearchTerm) ||
            u.FirstName.ToLower().Contains(normalizedSearchTerm) ||
            u.LastName.ToLower().Contains(normalizedSearchTerm));
        
        AddInclude(u => u.Tenant);
        AddInclude(u => u.UserRoles);
        AddOrderBy(u => u.Username);
        ApplyPaging((pageNumber - 1) * pageSize, pageSize);
    }
}
