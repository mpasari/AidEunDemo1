using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.Core.Tools;

public class ToolParameterValidationResult : IToolParameterValidationResult
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
    public string? Suggestion { get; set; }
    
    public string ParameterName { get; set; } = "";
    public object? Value { get; set; }
    public string? ExpectedType { get; set; }
    public string? ExpectedFormat { get; set; }
    
    public DateTime ValidatedAt { get; set; }
    public TimeSpan ValidationTime { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}
