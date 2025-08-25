using AssistantDemo.Auth.Interfaces;
using AssistantDemo.Auth.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AssistantDemo.Auth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Login attempt for user {Username} in tenant {TenantCode}", request.Username, request.TenantCode);

            var authResult = await _authService.AuthenticateAsync(request.Username, request.Password, request.TenantCode);

            if (!authResult.Success)
            {
                _logger.LogWarning("Login failed for user {Username}: {ErrorMessage}", request.Username, authResult.ErrorMessage);
                return Unauthorized(new { error = authResult.ErrorMessage });
            }

            // Get user roles and permissions for the response
            // TODO: Implement proper role and permission retrieval when data layer is ready
            var roles = new List<string>();
            var permissions = new List<string>();

            if (request.Username == "admin")
            {
                roles.Add("SystemAdmin");
                permissions.AddRange(new[] { "user.manage", "tenant.manage", "system.manage", "tool.manage", "prompt.manage" });
            }
            else if (request.Username == "tenantadmin")
            {
                roles.Add("TenantAdmin");
                permissions.AddRange(new[] { "user.manage", "tool.manage", "prompt.manage" });
            }
            else
            {
                roles.Add("NormalUser");
                permissions.AddRange(new[] { "tool.use", "conversation.manage" });
            }

            var response = new LoginResponse
            {
                Success = true,
                AccessToken = authResult.AccessToken,
                RefreshToken = authResult.RefreshToken,
                ExpiresAt = authResult.ExpiresAt,
                User = new UserInfo
                {
                    Id = authResult.User!.Id,
                    Username = authResult.User.Username,
                    Email = authResult.User.Email,
                    FirstName = authResult.User.FirstName,
                    LastName = authResult.User.LastName,
                    TenantCode = request.TenantCode,
                    IsActive = authResult.User.IsActive
                },
                Roles = roles,
                Permissions = permissions
            };

            _logger.LogInformation("Login successful for user {Username}", request.Username);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for user {Username}", request.Username);
            return StatusCode(500, new { error = "An error occurred during login" });
        }
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<LoginResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Token refresh attempt");

            var authResult = await _authService.RefreshTokenAsync(request.RefreshToken);

            if (!authResult.Success)
            {
                _logger.LogWarning("Token refresh failed: {ErrorMessage}", authResult.ErrorMessage);
                return Unauthorized(new { error = authResult.ErrorMessage });
            }

            var response = new LoginResponse
            {
                Success = true,
                AccessToken = authResult.AccessToken,
                RefreshToken = authResult.RefreshToken,
                ExpiresAt = authResult.ExpiresAt,
                User = new UserInfo
                {
                    Id = authResult.User!.Id,
                    Username = authResult.User.Username,
                    Email = authResult.User.Email,
                    FirstName = authResult.User.FirstName,
                    LastName = authResult.User.LastName,
                    TenantCode = "DEMO", // TODO: Get from actual user data
                    IsActive = authResult.User.IsActive
                }
            };

            _logger.LogInformation("Token refresh successful");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return StatusCode(500, new { error = "An error occurred during token refresh" });
        }
    }

    [HttpPost("logout")]
    public async Task<ActionResult> Logout([FromBody] RefreshTokenRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Logout attempt");

            var revoked = await _authService.RevokeTokenAsync(request.RefreshToken);

            if (revoked)
            {
                _logger.LogInformation("Logout successful");
                return Ok(new { message = "Logout successful" });
            }
            else
            {
                _logger.LogWarning("Logout failed: Invalid refresh token");
                return BadRequest(new { error = "Invalid refresh token" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout");
            return StatusCode(500, new { error = "An error occurred during logout" });
        }
    }

    [HttpGet("validate")]
    public async Task<ActionResult> ValidateToken([FromHeader(Name = "Authorization")] string? authorization)
    {
        try
        {
            if (string.IsNullOrEmpty(authorization) || !authorization.StartsWith("Bearer "))
            {
                return Unauthorized(new { error = "Authorization header with Bearer token is required" });
            }

            var token = authorization.Substring("Bearer ".Length);
            var isValid = await _authService.ValidateTokenAsync(token);

            if (isValid)
            {
                return Ok(new { valid = true, message = "Token is valid" });
            }
            else
            {
                return Unauthorized(new { valid = false, error = "Token is invalid or expired" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token validation");
            return StatusCode(500, new { error = "An error occurred during token validation" });
        }
    }

    [HttpGet("health")]
    public ActionResult Health()
    {
        return Ok(new { status = "healthy", service = "Auth", timestamp = DateTime.UtcNow });
    }
}
