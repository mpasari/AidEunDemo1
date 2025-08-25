using AssistantDemo.Core.Entities;

namespace AssistantDemo.Auth.Interfaces;

public interface IAuthService
{
    Task<AuthResult> AuthenticateAsync(string username, string password, string tenantCode);
    Task<AuthResult> RefreshTokenAsync(string refreshToken);
    Task<bool> RevokeTokenAsync(string refreshToken);
    Task<bool> ValidateTokenAsync(string token);
    Task<User> GetUserFromTokenAsync(string token);
}

public record AuthResult
{
    public bool Success { get; init; }
    public string? AccessToken { get; init; }
    public string? RefreshToken { get; init; }
    public DateTime? ExpiresAt { get; init; }
    public string? ErrorMessage { get; init; }
    public User? User { get; init; }
}
