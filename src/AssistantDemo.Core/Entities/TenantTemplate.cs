using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class TenantTemplate : BaseTemplate
{
    // Additional properties expected by Infrastructure
    public string TemplateType { get; set; } = string.Empty;
    public string Configuration { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; }
    public int UsageCount { get; set; }
}
