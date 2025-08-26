using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public abstract class BaseEntity
{
    [Key]
    public Guid Id { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime? UpdatedAt { get; set; }
    
    public User CreatedByUser { get; set; } = null!;
    
    public User? UpdatedByUser { get; set; }
    
    public bool IsDeleted { get; set; }
    
    public DateTime? DeletedAt { get; set; }
    
    public User? DeletedByUser { get; set; }
    
    public Tenant Tenant { get; set; } = null!;
    
    // Computed properties for backward compatibility
    public Guid CreatedBy => CreatedByUser.Id;
    public Guid? UpdatedBy => UpdatedByUser?.Id;
    public Guid? DeletedBy => DeletedByUser?.Id;
    public Guid TenantId => Tenant.Id;
}
