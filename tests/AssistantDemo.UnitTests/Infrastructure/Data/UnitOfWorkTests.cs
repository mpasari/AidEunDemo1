using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AssistantDemo.Core.Entities;
using AssistantDemo.Core.Interfaces;
using AssistantDemo.Infrastructure.Data;
using Xunit;

namespace AssistantDemo.UnitTests.Infrastructure.Data;

public class UnitOfWorkTests : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly ApplicationDbContext _context;
    private readonly IUnitOfWork _unitOfWork;

    public UnitOfWorkTests()
    {
        var services = new ServiceCollection();
        
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()));
        
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        _serviceProvider = services.BuildServiceProvider();
        _context = _serviceProvider.GetRequiredService<ApplicationDbContext>();
        _unitOfWork = _serviceProvider.GetRequiredService<IUnitOfWork>();
        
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

        _context.Tenants.Add(tenant);
        _context.SaveChanges();
    }

    [Fact]
    public async Task Repository_ReturnsRepositoryInstance()
    {
        // Act
        var userRepository = _unitOfWork.Repository<User>();

        // Assert
        Assert.NotNull(userRepository);
    }

    [Fact]
    public async Task SaveChangesAsync_ReturnsCorrectCount()
    {
        // Arrange
        var tenant = await _context.Tenants.FirstAsync();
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

        var repository = _unitOfWork.Repository<User>();
        await repository.AddAsync(user);

        // Act
        var result = await _unitOfWork.SaveChangesAsync();

        // Assert
        Assert.Equal(1, result);
        Assert.True(await _context.Users.AnyAsync(u => u.Id == user.Id));
    }

    [Fact]
    public async Task Transaction_Commit_SavesChanges()
    {
        // Arrange
        var tenant = await _context.Tenants.FirstAsync();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "transactionuser",
            Email = "transaction@test.com",
            FirstName = "Transaction",
            LastName = "User",
            TenantId = tenant.Id,
            IsActive = true
        };

        var repository = _unitOfWork.Repository<User>();
        await repository.AddAsync(user);

        // Act
        await _unitOfWork.BeginTransactionAsync();
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitTransactionAsync();

        // Assert
        Assert.True(await _context.Users.AnyAsync(u => u.Id == user.Id));
    }

    [Fact]
    public async Task Transaction_Rollback_DoesNotSaveChanges()
    {
        // Arrange
        var tenant = await _context.Tenants.FirstAsync();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "rollbackuser",
            Email = "rollback@test.com",
            FirstName = "Rollback",
            LastName = "User",
            TenantId = tenant.Id,
            IsActive = true
        };

        var repository = _unitOfWork.Repository<User>();
        await repository.AddAsync(user);

        // Act
        await _unitOfWork.BeginTransactionAsync();
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.RollbackTransactionAsync();

        // Assert
        Assert.False(await _context.Users.AnyAsync(u => u.Id == user.Id));
    }

    [Fact]
    public async Task CanConnectAsync_ReturnsTrue()
    {
        // Act
        var result = await _unitOfWork.CanConnectAsync();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task BeginTransaction_WhenTransactionInProgress_ThrowsException()
    {
        // Arrange
        await _unitOfWork.BeginTransactionAsync();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _unitOfWork.BeginTransactionAsync());
    }

    [Fact]
    public async Task CommitTransaction_WhenNoTransaction_ThrowsException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _unitOfWork.CommitTransactionAsync());
    }

    [Fact]
    public async Task RollbackTransaction_WhenNoTransaction_ThrowsException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _unitOfWork.RollbackTransactionAsync());
    }

    public void Dispose()
    {
        _unitOfWork?.Dispose();
        _context?.Dispose();
        _serviceProvider?.Dispose();
    }
}
