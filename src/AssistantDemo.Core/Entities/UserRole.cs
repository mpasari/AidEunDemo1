using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class UserRole : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
    
    public DateTime AssignedAt { get; set; }
    
    public string AssignedBy { get; set; } = string.Empty;
    
    public DateTime? ExpiresAt { get; set; }
    
    // Additional properties expected by Infrastructure
    public bool IsActive { get; set; } = true;
    public User AssignedByUser { get; set; } = null!;
}
