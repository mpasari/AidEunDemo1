using AssistantDemo.Auth.Interfaces;
using AssistantDemo.Auth.Models;
using AssistantDemo.Auth.Services;
using AssistantDemo.Core.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AssistantDemo.UnitTests;

public class AuthTests
{
    private readonly Mock<ILogger<AuthService>> _mockLogger;
    private readonly Mock<ILogger<UserService>> _mockUserLogger;
    private readonly Mock<ILogger<JwtService>> _mockJwtLogger;
    private readonly IConfiguration _configuration;

    public AuthTests()
    {
        _mockLogger = new Mock<ILogger<AuthService>>();
        _mockUserLogger = new Mock<ILogger<UserService>>();
        _mockJwtLogger = new Mock<ILogger<JwtService>>();
        
        var configValues = new Dictionary<string, string>
        {
            {"Jwt:Key", "TestKey123!@#ThisIsATestKeyForUnitTesting"},
            {"Jwt:Issuer", "TestIssuer"},
            {"Jwt:Audience", "TestAudience"},
            {"Jwt:AccessTokenExpirationMinutes", "60"}
        };
        
        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configValues)
            .Build();
    }

    [Fact]
    public async Task JwtService_GenerateAccessToken_ShouldReturnValidToken()
    {
        // Arrange
        var jwtService = new JwtService(_configuration);
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@example.com",
            TenantId = Guid.NewGuid(),
            IsActive = true
        };
        var roles = new List<string> { "User" };
        var tenantCode = "TEST";

        // Act
        var token = jwtService.GenerateAccessToken(user, roles, tenantCode);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
        
        var principal = jwtService.ValidateToken(token);
        Assert.NotNull(principal);
        Assert.Equal(user.Username, principal.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value);
        Assert.Equal(user.Email, principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value);
        Assert.Equal(tenantCode, principal.FindFirst("tenant_code")?.Value);
    }

    [Fact]
    public async Task JwtService_GenerateRefreshToken_ShouldReturnValidToken()
    {
        // Arrange
        var jwtService = new JwtService(_configuration);

        // Act
        var token1 = jwtService.GenerateRefreshToken();
        var token2 = jwtService.GenerateRefreshToken();

        // Assert
        Assert.NotNull(token1);
        Assert.NotNull(token2);
        Assert.NotEmpty(token1);
        Assert.NotEmpty(token2);
        Assert.NotEqual(token1, token2); // Should be different each time
    }

    [Fact]
    public async Task UserService_GetUserByUsername_ShouldReturnCorrectUser()
    {
        // Arrange
        var userService = new UserService(_mockUserLogger.Object);

        // Act
        var adminUser = await userService.GetUserByUsernameAsync("admin", "SYSTEM");
        var tenantAdminUser = await userService.GetUserByUsernameAsync("tenantadmin", "DEMO");
        var normalUser = await userService.GetUserByUsernameAsync("user", "DEMO");
        var invalidUser = await userService.GetUserByUsernameAsync("invalid", "DEMO");

        // Assert
        Assert.NotNull(adminUser);
        Assert.Equal("admin", adminUser.Username);
        Assert.Equal("admin@assistantdemo.com", adminUser.Email);
        Assert.True(adminUser.IsActive);

        Assert.NotNull(tenantAdminUser);
        Assert.Equal("tenantadmin", tenantAdminUser.Username);
        Assert.Equal("tenantadmin@demo.com", tenantAdminUser.Email);

        Assert.NotNull(normalUser);
        Assert.Equal("user", normalUser.Username);
        Assert.Equal("user@demo.com", normalUser.Email);

        Assert.Null(invalidUser);
    }

    [Fact]
    public async Task UserService_ValidatePassword_ShouldReturnCorrectResult()
    {
        // Arrange
        var userService = new UserService(_mockUserLogger.Object);
        var user = new User { Username = "testuser" };

        // Act
        var validPassword = await userService.ValidatePasswordAsync(user, "password123");
        var invalidPassword = await userService.ValidatePasswordAsync(user, "wrongpassword");

        // Assert
        Assert.True(validPassword);
        Assert.False(invalidPassword);
    }

    [Fact]
    public async Task UserService_GetUserRoles_ShouldReturnCorrectRoles()
    {
        // Arrange
        var userService = new UserService(_mockUserLogger.Object);
        
        // Create GUIDs that will definitely contain the expected substrings
        var adminUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var tenantAdminUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var normalUserId = Guid.Parse("33333333-3333-3333-3333-333333333333");

        // Act
        var adminRoles = await userService.GetUserRolesAsync(adminUserId, Guid.NewGuid());
        var tenantAdminRoles = await userService.GetUserRolesAsync(tenantAdminUserId, Guid.NewGuid());
        var normalUserRoles = await userService.GetUserRolesAsync(normalUserId, Guid.NewGuid());



        // Assert
        Assert.Contains("SystemAdmin", adminRoles);
        Assert.Contains("TenantAdmin", tenantAdminRoles);
        Assert.Contains("NormalUser", normalUserRoles);
    }

    [Fact]
    public async Task AuthService_AuthenticateAsync_ShouldReturnSuccessForValidCredentials()
    {
        // Arrange
        var userService = new UserService(_mockUserLogger.Object);
        var jwtService = new JwtService(_configuration);
        var authService = new AuthService(userService, jwtService, _mockLogger.Object);

        // Act
        var result = await authService.AuthenticateAsync("admin", "password123", "SYSTEM");

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.AccessToken);
        Assert.NotNull(result.RefreshToken);
        Assert.NotNull(result.User);
        Assert.Equal("admin", result.User.Username);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public async Task AuthService_AuthenticateAsync_ShouldReturnFailureForInvalidCredentials()
    {
        // Arrange
        var userService = new UserService(_mockUserLogger.Object);
        var jwtService = new JwtService(_configuration);
        var authService = new AuthService(userService, jwtService, _mockLogger.Object);

        // Act
        var result = await authService.AuthenticateAsync("admin", "wrongpassword", "SYSTEM");

        // Assert
        Assert.False(result.Success);
        Assert.Null(result.AccessToken);
        Assert.Null(result.RefreshToken);
        Assert.NotNull(result.ErrorMessage);
        Assert.Equal("Invalid credentials", result.ErrorMessage);
    }

    [Fact]
    public async Task AuthService_ValidateTokenAsync_ShouldReturnTrueForValidToken()
    {
        // Arrange
        var userService = new UserService(_mockUserLogger.Object);
        var jwtService = new JwtService(_configuration);
        var authService = new AuthService(userService, jwtService, _mockLogger.Object);

        // First authenticate to get a valid token
        var authResult = await authService.AuthenticateAsync("admin", "password123", "SYSTEM");
        Assert.True(authResult.Success);

        // Act
        var isValid = await authService.ValidateTokenAsync(authResult.AccessToken!);

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public async Task AuthService_ValidateTokenAsync_ShouldReturnFalseForInvalidToken()
    {
        // Arrange
        var userService = new UserService(_mockUserLogger.Object);
        var jwtService = new JwtService(_configuration);
        var authService = new AuthService(userService, jwtService, _mockLogger.Object);

        // Act
        var isValid = await authService.ValidateTokenAsync("invalid.token.here");

        // Assert
        Assert.False(isValid);
    }
}
