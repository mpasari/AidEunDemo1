using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AssistantDemo.Core.Entities;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.Infrastructure.Data;
using AssistantDemo.Infrastructure.Data.Repositories;
using Xunit;

namespace AssistantDemo.UnitTests.Infrastructure.Data;

public class RepositoryTests : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly ApplicationDbContext _context;
    private readonly IRepository<User> _userRepository;

    public RepositoryTests()
    {
        var services = new ServiceCollection();
        
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()));
        
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        
        _serviceProvider = services.BuildServiceProvider();
        _context = _serviceProvider.GetRequiredService<ApplicationDbContext>();
        _userRepository = _serviceProvider.GetRequiredService<IRepository<User>>();
        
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

        _context.Tenants.Add(tenant);
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    [Fact]
    public async Task GetByIdAsync_ExistingUser_ReturnsUser()
    {
        // Arrange
        var existingUser = await _context.Users.FirstAsync();

        // Act
        var result = await _userRepository.GetByIdAsync(existingUser.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(existingUser.Id, result.Id);
        Assert.Equal(existingUser.Username, result.Username);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingUser_ReturnsNull()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act
        var result = await _userRepository.GetByIdAsync(nonExistingId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllUsers()
    {
        // Act
        var result = await _userRepository.GetAllAsync();

        // Assert
        Assert.NotEmpty(result);
        Assert.Equal(1, result.Count());
    }

    [Fact]
    public async Task FindAsync_WithPredicate_ReturnsMatchingUsers()
    {
        // Act
        var result = await _userRepository.FindAsync(u => u.Username == "testuser");

        // Assert
        Assert.NotEmpty(result);
        Assert.Equal(1, result.Count());
        Assert.Equal("testuser", result.First().Username);
    }

    [Fact]
    public async Task AddAsync_NewUser_AddsToDatabase()
    {
        // Arrange
        var newUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "newuser",
            Email = "new@test.com",
            FirstName = "New",
            LastName = "User",
            TenantId = (await _context.Tenants.FirstAsync()).Id,
            IsActive = true
        };

        // Act
        var result = await _userRepository.AddAsync(newUser);
        await _context.SaveChangesAsync();

        // Assert
        Assert.Equal(newUser.Id, result.Id);
        Assert.True(await _context.Users.AnyAsync(u => u.Id == newUser.Id));
    }

    [Fact]
    public async Task UpdateAsync_ExistingUser_UpdatesInDatabase()
    {
        // Arrange
        var existingUser = await _context.Users.FirstAsync();
        var newUsername = "updateduser";

        // Act
        existingUser.Username = newUsername;
        await _userRepository.UpdateAsync(existingUser);
        await _context.SaveChangesAsync();

        // Assert
        var updatedUser = await _context.Users.FindAsync(existingUser.Id);
        Assert.Equal(newUsername, updatedUser?.Username);
    }

    [Fact]
    public async Task DeleteAsync_ExistingUser_RemovesFromDatabase()
    {
        // Arrange
        var existingUser = await _context.Users.FirstAsync();

        // Act
        await _userRepository.DeleteAsync(existingUser);
        await _context.SaveChangesAsync();

        // Assert
        Assert.False(await _context.Users.AnyAsync(u => u.Id == existingUser.Id));
    }

    [Fact]
    public async Task GetPagedAsync_WithPaging_ReturnsCorrectPage()
    {
        // Arrange - Add more users for paging
        var tenant = await _context.Tenants.FirstAsync();
        for (int i = 1; i <= 5; i++)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = $"user{i}",
                Email = $"user{i}@test.com",
                FirstName = $"User{i}",
                LastName = "Test",
                TenantId = tenant.Id,
                IsActive = true
            };
            _context.Users.Add(user);
        }
        await _context.SaveChangesAsync();

        // Act
        var result = await _userRepository.GetPagedAsync(pageNumber: 2, pageSize: 2);

        // Assert
        Assert.Equal(2, result.Items.Count());
        Assert.Equal(6, result.TotalCount); // 1 original + 5 new
    }

    public void Dispose()
    {
        _context?.Dispose();
        _serviceProvider?.Dispose();
    }
}
