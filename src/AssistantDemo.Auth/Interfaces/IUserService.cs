using AssistantDemo.Core.Entities;

namespace AssistantDemo.Auth.Interfaces;

public interface IUserService
{
    Task<User?> GetUserByUsernameAsync(string username, string tenantCode);
    Task<bool> ValidatePasswordAsync(User user, string password);
    Task<List<string>> GetUserRolesAsync(Guid userId, Guid tenantId);
    Task<bool> HasPermissionAsync(Guid userId, Guid tenantId, string permission);
    Task<List<Permission>> GetUserPermissionsAsync(Guid userId, Guid tenantId);
    Task<bool> IsUserActiveAsync(Guid userId, Guid tenantId);
}
