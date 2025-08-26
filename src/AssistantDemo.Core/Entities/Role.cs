using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class Role : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty; // SYSTEM_ADMIN, TENANT_ADMIN, USER
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public bool IsSystemRole { get; set; } = false;
    
    public List<UserRole> UserRoles { get; set; } = new();
    
    public List<RolePermission> RolePermissions { get; set; } = new();
    
    // Additional properties expected by Infrastructure
    public List<Permission> Permissions { get; set; } = new();
}
