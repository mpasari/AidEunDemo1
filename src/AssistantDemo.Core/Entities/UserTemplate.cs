using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class UserTemplate : BaseTemplate
{
    public Guid? TenantTemplateId { get; set; }
    public TenantTemplate? TenantTemplate { get; set; }
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public bool IsOverride { get; set; } = false;
    
    public bool IsPersonal { get; set; } = true;
}
