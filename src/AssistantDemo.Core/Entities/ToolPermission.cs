using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class ToolPermission : BaseEntity
{
    public string PermissionType { get; set; } = string.Empty; // Execute, Read, Write, Admin
    public string PermissionLevel { get; set; } = "Read"; // Read, Write, Execute, Admin
    public bool IsActive { get; set; } = true;
    public DateTime GrantedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string? Reason { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
    
    // Navigation properties
    public Guid ToolId { get; set; }
    public MCPTool Tool { get; set; } = null!;
    public Guid? ToolFunctionId { get; set; }
    public MCPToolFunction? ToolFunction { get; set; }
    public Guid? RoleId { get; set; }
    public Role? Role { get; set; }
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    public Guid GrantedBy { get; set; }
    public User GrantedByUser { get; set; } = null!;
}
