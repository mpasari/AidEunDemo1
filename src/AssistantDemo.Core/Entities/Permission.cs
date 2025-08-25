using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class Permission : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string Code { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Resource { get; set; } = string.Empty; // Tool, Conversation, Template, etc.
    
    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = string.Empty; // Create, Read, Update, Delete, Execute
    
    public bool IsActive { get; set; } = true;
    
    public List<RolePermission> RolePermissions { get; set; } = new();
}
