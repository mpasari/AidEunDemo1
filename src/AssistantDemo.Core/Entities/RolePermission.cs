using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class RolePermission : BaseEntity
{
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
    
    public Guid PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;
    
    public DateTime GrantedAt { get; set; }
    
    public string GrantedBy { get; set; } = string.Empty;
    
    public DateTime? ExpiresAt { get; set; }
}
