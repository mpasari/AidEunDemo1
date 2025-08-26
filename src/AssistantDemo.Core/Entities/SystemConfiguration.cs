using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class SystemConfiguration : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DataType { get; set; } = "String"; // String, Number, Boolean, JSON, etc.
    public bool IsEncrypted { get; set; }
    public bool IsReadOnly { get; set; }
    public bool IsActive { get; set; } = true;
    public string Category { get; set; } = "General";
    public string? Subcategory { get; set; }
    public string? ValidationRules { get; set; }
    public string? DefaultValue { get; set; }
}
