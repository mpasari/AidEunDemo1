using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AssistantDemo.Core.Entities;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.Infrastructure.Data.Repositories;
using Xunit;

namespace AssistantDemo.UnitTests.Infrastructure.Data.Repositories;

public class UserRepositoryTests : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly ApplicationDbContext _context;
    private readonly IUserRepository _userRepository;

    public UserRepositoryTests()
    {
        var services = new ServiceCollection();
        
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()));
        
        services.AddScoped<IUserRepository, UserRepository>();
        
        _serviceProvider = services.BuildServiceProvider();
        _context = _serviceProvider.GetRequiredService<ApplicationDbContext>();
        _userRepository = _serviceProvider.GetRequiredService<IUserRepository>();
        
        // Seed test data
        SeedTestData();
    }

    private void SeedTestData()
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Test Tenant",
            Domain = "test.com",
            IsActive = true
        };

        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = "User",
            Description = "Regular user role",
            IsActive = true
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@test.com",
            FirstName = "Test",
            LastName = "User",
            TenantId = tenant.Id,
            IsActive = true
        };

        var userRole = new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            RoleId = role.Id
        };

        _context.Tenants.Add(tenant);
        _context.Roles.Add(role);
        _context.Users.Add(user);
        _context.UserRoles.Add(userRole);
        _context.SaveChanges();
    }

    [Fact]
    public async Task GetByUsernameAsync_ExistingUsername_ReturnsUser()
    {
        // Act
        var result = await _userRepository.GetByUsernameAsync("testuser");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("testuser", result.Username);
        Assert.NotNull(result.Tenant);
        Assert.NotNull(result.UserRoles);
    }

    [Fact]
    public async Task GetByUsernameAsync_NonExistingUsername_ReturnsNull()
    {
        // Act
        var result = await _userRepository.GetByUsernameAsync("nonexisting");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByEmailAsync_ExistingEmail_ReturnsUser()
    {
        // Act
        var result = await _userRepository.GetByEmailAsync("test@test.com");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("test@test.com", result.Email);
    }

    [Fact]
    public async Task GetByTenantAsync_ExistingTenant_ReturnsUsers()
    {
        // Arrange
        var tenant = await _context.Tenants.FirstAsync();

        // Act
        var result = await _userRepository.GetByTenantAsync(tenant.Id);

        // Assert
        Assert.NotEmpty(result);
        Assert.All(result, u => Assert.Equal(tenant.Id, u.TenantId));
    }

    [Fact]
    public async Task GetByRoleAsync_ExistingRole_ReturnsUsers()
    {
        // Arrange
        var role = await _context.Roles.FirstAsync();

        // Act
        var result = await _userRepository.GetByRoleAsync(role.Id);

        // Assert
        Assert.NotEmpty(result);
        Assert.All(result, u => Assert.True(u.UserRoles.Any(ur => ur.RoleId == role.Id)));
    }

    [Fact]
    public async Task GetActiveUsersAsync_ReturnsActiveUsers()
    {
        // Act
        var result = await _userRepository.GetActiveUsersAsync();

        // Assert
        Assert.NotEmpty(result);
        Assert.All(result, u => Assert.True(u.IsActive));
    }

    [Fact]
    public async Task UsernameExistsAsync_ExistingUsername_ReturnsTrue()
    {
        // Act
        var result = await _userRepository.UsernameExistsAsync("testuser");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task UsernameExistsAsync_NonExistingUsername_ReturnsFalse()
    {
        // Act
        var result = await _userRepository.UsernameExistsAsync("nonexisting");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task EmailExistsAsync_ExistingEmail_ReturnsTrue()
    {
        // Act
        var result = await _userRepository.EmailExistsAsync("test@test.com");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task SearchUsersAsync_WithSearchTerm_ReturnsMatchingUsers()
    {
        // Act
        var result = await _userRepository.SearchUsersAsync("test");

        // Assert
        Assert.NotEmpty(result);
        Assert.All(result, u => 
            u.Username.Contains("test", StringComparison.OrdinalIgnoreCase) ||
            u.Email.Contains("test", StringComparison.OrdinalIgnoreCase) ||
            u.FirstName.Contains("test", StringComparison.OrdinalIgnoreCase) ||
            u.LastName.Contains("test", StringComparison.OrdinalIgnoreCase));
    }

    public void Dispose()
    {
        _context?.Dispose();
        _serviceProvider?.Dispose();
    }
}
