using AssistantDemo.Auth.Interfaces;
using AssistantDemo.Core.Entities;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.Auth.Services;

public class UserService : IUserService
{
    private readonly ILogger<UserService> _logger;
    // TODO: Add repository dependency when implementing data access layer

    public UserService(ILogger<UserService> logger)
    {
        _logger = logger;
    }

    public async Task<User?> GetUserByUsernameAsync(string username, string tenantCode)
    {
        // TODO: Implement actual data access when repository layer is ready
        // For now, return mock data for testing
        await Task.Delay(1); // Simulate async operation

        if (username == "admin" && tenantCode == "SYSTEM")
        {
            return new User
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Email = "admin@assistantdemo.com",
                FirstName = "System",
                LastName = "Administrator",
                TenantId = new Tenant { Id = Guid.NewGuid(), // System tenant ID
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedByUser = "system"
            };
        }

        if (username == "tenantadmin" && tenantCode == "DEMO")
        {
            return new User
            {
                Id = Guid.NewGuid(),
                Username = "tenantadmin",
                Email = "tenantadmin@demo.com",
                FirstName = "Tenant",
                LastName = "Administrator",
                Tenant = new Tenant { Id = Guid.NewGuid() }, // Demo tenant ID
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedByUser = "system"
            };
        }

        if (username == "user" && tenantCode == "DEMO")
        {
            return new User
            {
                Id = Guid.NewGuid(),
                Username = "user",
                Email = "user@demo.com",
                FirstName = "Normal",
                LastName = "User",
                TenantId = new Tenant { Id = Guid.NewGuid(), // Demo tenant ID
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "system"
            };
        }

        return null;
    }

    public async Task<bool> ValidatePasswordAsync(User user, string password)
    {
        // TODO: Implement actual password hashing and validation
        // For now, use simple validation for testing
        await Task.Delay(1); // Simulate async operation

        // In production, this should use proper password hashing (e.g., BCrypt)
        return password == "password123";
    }

    public async Task<List<string>> GetUserRolesAsync(Guid userId, Guid tenantId)
    {
        // TODO: Implement actual role retrieval when repository layer is ready
        await Task.Delay(1); // Simulate async operation

        // Mock roles for testing - use a more deterministic approach
        var userIdStr = userId.ToString();
        
        // Check for specific GUID patterns for testing
        if (userIdStr.StartsWith("11111111"))
        {
            return new List<string> { "SystemAdmin" };
        }
        else if (userIdStr.StartsWith("22222222"))
        {
            return new List<string> { "TenantAdmin" };
        }
        else if (userIdStr.StartsWith("33333333"))
        {
            return new List<string> { "NormalUser" };
        }
        else
        {
            // Fallback logic for other GUIDs
            if (userIdStr.Contains("admin") || userIdStr.Contains("Admin"))
            {
                return new List<string> { "SystemAdmin" };
            }
            else if (userIdStr.Contains("tenant") || userIdStr.Contains("Tenant"))
            {
                return new List<string> { "TenantAdmin" };
            }
            else
            {
                return new List<string> { "NormalUser" };
            }
        }
    }

    public async Task<bool> HasPermissionAsync(Guid userId, Guid tenantId, string permission)
    {
        var permissions = await GetUserPermissionsAsync(userId, tenantId);
        return permissions.Any(p => p.Name == permission);
    }

    public async Task<List<Permission>> GetUserPermissionsAsync(Guid userId, Guid tenantId)
    {
        // TODO: Implement actual permission retrieval when repository layer is ready
        await Task.Delay(1); // Simulate async operation

        // Mock permissions for testing
        var permissions = new List<Permission>();

        if (userId.ToString().Contains("admin"))
        {
            permissions.AddRange(new[]
            {
                new Permission { Name = "user.manage", Description = "Manage users" },
                new Permission { Name = "tenant.manage", Description = "Manage tenants" },
                new Permission { Name = "system.manage", Description = "Manage system" },
                new Permission { Name = "tool.manage", Description = "Manage tools" },
                new Permission { Name = "prompt.manage", Description = "Manage prompts" }
            });
        }
        else if (userId.ToString().Contains("tenantadmin"))
        {
            permissions.AddRange(new[]
            {
                new Permission { Name = "user.manage", Description = "Manage users" },
                new Permission { Name = "tool.manage", Description = "Manage tools" },
                new Permission { Name = "prompt.manage", Description = "Manage prompts" }
            });
        }
        else
        {
            permissions.AddRange(new[]
            {
                new Permission { Name = "tool.use", Description = "Use tools" },
                new Permission { Name = "conversation.manage", Description = "Manage conversations" }
            });
        }

        return permissions;
    }

    public async Task<bool> IsUserActiveAsync(Guid userId, Guid tenantId)
    {
        // TODO: Implement actual user status check when repository layer is ready
        await Task.Delay(1); // Simulate async operation

        // For now, assume all users are active
        return true;
    }
}
