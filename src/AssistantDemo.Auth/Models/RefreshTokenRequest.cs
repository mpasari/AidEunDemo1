using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Auth.Models;

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
