using System.Security.Claims;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Auth.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(User user, List<string> roles, string tenantCode);
    string GenerateRefreshToken();
    ClaimsPrincipal? ValidateToken(string token);
    string? GetClaimValue(ClaimsPrincipal principal, string claimType);
    bool IsTokenExpired(string token);
}
