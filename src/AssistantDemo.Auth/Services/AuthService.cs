using AssistantDemo.Auth.Interfaces;
using AssistantDemo.Core.Entities;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace AssistantDemo.Auth.Services;

public class AuthService : IAuthService
{
    private readonly IUserService _userService;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;
    private readonly Dictionary<string, string> _refreshTokens = new(); // TODO: Replace with Redis in production

    public AuthService(IUserService userService, IJwtService jwtService, ILogger<AuthService> logger)
    {
        _userService = userService;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<AuthResult> AuthenticateAsync(string username, string password, string tenantCode)
    {
        try
        {
            _logger.LogInformation("Attempting authentication for user {Username} in tenant {TenantCode}", username, tenantCode);

            // Get user by username and tenant
            var user = await _userService.GetUserByUsernameAsync(username, tenantCode);
            if (user == null)
            {
                _logger.LogWarning("User {Username} not found in tenant {TenantCode}", username, tenantCode);
                return new AuthResult { Success = false, ErrorMessage = "Invalid credentials" };
            }

            // Check if user is active
            if (!await _userService.IsUserActiveAsync(user.Id, user.Tenant.Id))
            {
                _logger.LogWarning("User {Username} is not active", username);
                return new AuthResult { Success = false, ErrorMessage = "User account is not active" };
            }

            // Validate password
            if (!await _userService.ValidatePasswordAsync(user, password))
            {
                _logger.LogWarning("Invalid password for user {Username}", username);
                return new AuthResult { Success = false, ErrorMessage = "Invalid credentials" };
            }

            // Get user roles
            var roles = await _userService.GetUserRolesAsync(user.Id, user.Tenant.Id);
            if (!roles.Any())
            {
                _logger.LogWarning("User {Username} has no roles assigned", username);
                return new AuthResult { Success = false, ErrorMessage = "User has no roles assigned" };
            }

            // Generate tokens
            var accessToken = _jwtService.GenerateAccessToken(user, roles, tenantCode);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Store refresh token (in production, this should be in Redis)
            _refreshTokens[refreshToken] = user.Id.ToString();

            var expiresAt = DateTime.UtcNow.AddMinutes(Convert.ToInt32("60")); // TODO: Get from configuration

            _logger.LogInformation("Successfully authenticated user {Username}", username);

            return new AuthResult
            {
                Success = true,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = expiresAt,
                User = user
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during authentication for user {Username}", username);
            return new AuthResult { Success = false, ErrorMessage = "An error occurred during authentication" };
        }
    }

    public async Task<AuthResult> RefreshTokenAsync(string refreshToken)
    {
        try
        {
            if (string.IsNullOrEmpty(refreshToken))
            {
                return new AuthResult { Success = false, ErrorMessage = "Refresh token is required" };
            }

            // Validate refresh token exists
            if (!_refreshTokens.TryGetValue(refreshToken, out var userIdStr))
            {
                return new AuthResult { Success = false, ErrorMessage = "Invalid refresh token" };
            }

            if (!Guid.TryParse(userIdStr, out var userId))
            {
                return new AuthResult { Success = false, ErrorMessage = "Invalid user ID in refresh token" };
            }

            // TODO: Get user from repository when data layer is implemented
            // For now, create a mock user
            var user = new User
            {
                Id = userId,
                Username = "user", // This should come from the actual user data
                Email = "user@example.com",
                TenantId = Guid.NewGuid(), // This should come from the actual user data
                IsActive = true
            };

            // Get user roles
            var roles = await _userService.GetUserRolesAsync(user.Id, user.Tenant.Id);
            if (!roles.Any())
            {
                return new AuthResult { Success = false, ErrorMessage = "User has no roles assigned" };
            }

            // Generate new tokens
            var newAccessToken = _jwtService.GenerateAccessToken(user, roles, "DEMO"); // TODO: Get actual tenant code
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            // Remove old refresh token and store new one
            _refreshTokens.Remove(refreshToken);
            _refreshTokens[newRefreshToken] = userId.ToString();

            var expiresAt = DateTime.UtcNow.AddMinutes(Convert.ToInt32("60")); // TODO: Get from configuration

            return new AuthResult
            {
                Success = true,
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = expiresAt,
                User = user
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return new AuthResult { Success = false, ErrorMessage = "An error occurred during token refresh" };
        }
    }

    public async Task<bool> RevokeTokenAsync(string refreshToken)
    {
        try
        {
            if (string.IsNullOrEmpty(refreshToken))
            {
                return false;
            }

            var removed = _refreshTokens.Remove(refreshToken);
            await Task.CompletedTask; // Simulate async operation
            return removed;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token revocation");
            return false;
        }
    }

    public async Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            if (string.IsNullOrEmpty(token))
            {
                return false;
            }

            var principal = _jwtService.ValidateToken(token);
            if (principal == null)
            {
                return false;
            }

            if (_jwtService.IsTokenExpired(token))
            {
                return false;
            }

            await Task.CompletedTask; // Simulate async operation
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token validation");
            return false;
        }
    }

    public async Task<User> GetUserFromTokenAsync(string token)
    {
        try
        {
            var principal = _jwtService.ValidateToken(token);
            if (principal == null)
            {
                throw new InvalidOperationException("Invalid token");
            }

            var userIdStr = _jwtService.GetClaimValue(principal, "user_id");
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            {
                throw new InvalidOperationException("Invalid user ID in token");
            }

            // TODO: Get user from repository when data layer is implemented
            // For now, return a mock user
            await Task.CompletedTask; // Simulate async operation

            return new User
            {
                Id = userId,
                Username = _jwtService.GetClaimValue(principal, ClaimTypes.Name) ?? "unknown",
                Email = _jwtService.GetClaimValue(principal, ClaimTypes.Email) ?? "unknown@example.com",
                TenantId = Guid.Parse(_jwtService.GetClaimValue(principal, "tenant_id") ?? Guid.Empty.ToString()),
                IsActive = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user from token");
            throw;
        }
    }
}
