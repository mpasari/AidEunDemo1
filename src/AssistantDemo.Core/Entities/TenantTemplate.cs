using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class TenantTemplate : BaseTemplate
{
    public Guid? SystemTemplateId { get; set; }
    public SystemTemplate? SystemTemplate { get; set; }
    
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    
    public bool IsOverride { get; set; } = false;
    
    public List<UserTemplate> UserOverrides { get; set; } = new();
}
