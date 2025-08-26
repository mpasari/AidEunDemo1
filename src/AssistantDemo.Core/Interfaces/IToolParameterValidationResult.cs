namespace AssistantDemo.Core.Interfaces;

public interface IToolParameterValidationResult
{
    bool IsValid { get; }
    string? ErrorMessage { get; }
    string? Suggestion { get; }
    
    // Validation details
    string ParameterName { get; }
    object? Value { get; }
    string? ExpectedType { get; }
    string? ExpectedFormat { get; }
    
    // Validation metadata
    DateTime ValidatedAt { get; }
    TimeSpan ValidationTime { get; }
    Dictionary<string, object> Metadata { get; }
}
