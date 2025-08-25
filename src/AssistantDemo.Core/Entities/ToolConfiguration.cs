using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class ToolConfiguration : BaseEntity
{
    public Guid ToolId { get; set; }
    public Tool Tool { get; set; } = null!;
    
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    
    public Guid? ToolFunctionId { get; set; }
    public ToolFunction? ToolFunction { get; set; }
    
    public bool IsEnabled { get; set; } = true;
    
    public bool IsVisible { get; set; } = true;
    
    public List<string> AllowedRoles { get; set; } = new();
    
    public List<string> AllowedUsers { get; set; } = new();
    
    public Dictionary<string, object> CustomSettings { get; set; } = new();
    
    public int MaxUsagePerDay { get; set; } = 0; // 0 = unlimited
    
    public int MaxUsagePerUser { get; set; } = 0; // 0 = unlimited
    
    public decimal? CostPerUse { get; set; }
    
    public Dictionary<string, object> Metadata { get; set; } = new();
}
