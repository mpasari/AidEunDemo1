using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Auth.Models;

public class LoginRequest
{
    [Required]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string TenantCode { get; set; } = string.Empty;

    public bool RememberMe { get; set; } = false;
}
