using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AssistantDemo.Core.Entities;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.Core.Specifications;
using AssistantDemo.Infrastructure.Data;
using Xunit;

namespace AssistantDemo.UnitTests.Infrastructure.Data;

public class SpecificationTests : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly ApplicationDbContext _context;
    private readonly ISpecificationEvaluator<User> _specificationEvaluator;

    public SpecificationTests()
    {
        var services = new ServiceCollection();
        
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()));
        
        services.AddScoped(typeof(ISpecificationEvaluator<>), typeof(SpecificationEvaluator<>));
        
        _serviceProvider = services.BuildServiceProvider();
        _context = _serviceProvider.GetRequiredService<ApplicationDbContext>();
        _specificationEvaluator = _serviceProvider.GetRequiredService<ISpecificationEvaluator<User>>();
        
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

        var adminRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "Admin",
            Description = "Admin role",
            IsActive = true
        };

        var users = new List<User>
        {
            new User
            {
                Id = Guid.NewGuid(),
                Username = "user1",
                Email = "user1@test.com",
                FirstName = "User1",
                LastName = "Test",
                TenantId = tenant.Id,
                IsActive = true
            },
            new User
            {
                Id = Guid.NewGuid(),
                Username = "user2",
                Email = "user2@test.com",
                FirstName = "User2",
                LastName = "Test",
                TenantId = tenant.Id,
                IsActive = false
            },
            new User
            {
                Id = Guid.NewGuid(),
                Username = "admin1",
                Email = "admin1@test.com",
                FirstName = "Admin1",
                LastName = "Test",
                TenantId = tenant.Id,
                IsActive = true
            }
        };

        var userRoles = new List<UserRole>
        {
            new UserRole { Id = Guid.NewGuid(), UserId = users[0].Id, RoleId = role.Id },
            new UserRole { Id = Guid.NewGuid(), UserId = users[1].Id, RoleId = role.Id },
            new UserRole { Id = Guid.NewGuid(), UserId = users[2].Id, RoleId = adminRole.Id }
        };

        _context.Tenants.Add(tenant);
        _context.Roles.AddRange(role, adminRole);
        _context.Users.AddRange(users);
        _context.UserRoles.AddRange(userRoles);
        _context.SaveChanges();
    }

    [Fact]
    public async Task ActiveUsersSpecification_ReturnsOnlyActiveUsers()
    {
        // Arrange
        var spec = new ActiveUsersSpecification();
        var query = _context.Users.AsQueryable();

        // Act
        var result = _specificationEvaluator.GetQuery(query, spec);
        var users = await result.ToListAsync();

        // Assert
        Assert.NotEmpty(users);
        Assert.All(users, u => Assert.True(u.IsActive));
        Assert.Equal(2, users.Count); // user1 and admin1 are active
    }

    [Fact]
    public async Task UsersByTenantSpecification_ReturnsUsersFromSpecificTenant()
    {
        // Arrange
        var tenant = await _context.Tenants.FirstAsync();
        var spec = new UsersByTenantSpecification(tenant.Id);
        var query = _context.Users.AsQueryable();

        // Act
        var result = _specificationEvaluator.GetQuery(query, spec);
        var users = await result.ToListAsync();

        // Assert
        Assert.NotEmpty(users);
        Assert.All(users, u => Assert.Equal(tenant.Id, u.TenantId));
        Assert.Equal(3, users.Count);
    }

    [Fact]
    public async Task UsersByRoleSpecification_ReturnsUsersWithSpecificRole()
    {
        // Arrange
        var role = await _context.Roles.FirstAsync(r => r.Name == "User");
        var spec = new UsersByRoleSpecification(role.Id);
        var query = _context.Users.AsQueryable();

        // Act
        var result = _specificationEvaluator.GetQuery(query, spec);
        var users = await result.ToListAsync();

        // Assert
        Assert.NotEmpty(users);
        Assert.Equal(2, users.Count); // user1 and user2 have User role
    }

    [Fact]
    public async Task UserSearchSpecification_WithPaging_ReturnsCorrectPage()
    {
        // Arrange
        var spec = new UserSearchSpecification("user", 1, 2);
        var query = _context.Users.AsQueryable();

        // Act
        var result = _specificationEvaluator.GetQuery(query, spec);
        var users = await result.ToListAsync();

        // Assert
        Assert.Equal(2, users.Count); // Page size is 2
        Assert.All(users, u => 
            u.Username.Contains("user", StringComparison.OrdinalIgnoreCase) ||
            u.Email.Contains("user", StringComparison.OrdinalIgnoreCase) ||
            u.FirstName.Contains("user", StringComparison.OrdinalIgnoreCase) ||
            u.LastName.Contains("user", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Specification_WithIncludes_LoadsRelatedData()
    {
        // Arrange
        var spec = new ActiveUsersSpecification();
        var query = _context.Users.AsQueryable();

        // Act
        var result = _specificationEvaluator.GetQuery(query, spec);
        var users = await result.ToListAsync();

        // Assert
        Assert.NotEmpty(users);
        var firstUser = users.First();
        Assert.NotNull(firstUser.Tenant);
        Assert.NotNull(firstUser.UserRoles);
    }

    [Fact]
    public async Task Specification_WithOrdering_ReturnsOrderedResults()
    {
        // Arrange
        var spec = new ActiveUsersSpecification();
        var query = _context.Users.AsQueryable();

        // Act
        var result = _specificationEvaluator.GetQuery(query, spec);
        var users = await result.ToListAsync();

        // Assert
        Assert.NotEmpty(users);
        var usernames = users.Select(u => u.Username).ToList();
        var sortedUsernames = usernames.OrderBy(u => u).ToList();
        Assert.Equal(sortedUsernames, usernames);
    }

    public void Dispose()
    {
        _context?.Dispose();
        _serviceProvider?.Dispose();
    }
}
