namespace AssistantDemo.Core.Interfaces;

public interface IToolParameter
{
    string Name { get; }
    string Description { get; }
    string Type { get; } // string, int, bool, object, array, etc.
    bool IsRequired { get; }
    object? DefaultValue { get; }
    
    // Parameter constraints
    string? Pattern { get; } // Regex pattern for validation
    object? Minimum { get; }
    object? Maximum { get; }
    int? MinLength { get; }
    int? MaxLength { get; }
    IEnumerable<object>? AllowedValues { get; }
    
    // Parameter metadata
    string? Format { get; } // date, email, uri, etc.
    string? Example { get; }
    Dictionary<string, object> Metadata { get; }
    
    // Parameter validation
    Task<bool> IsValidAsync(object value, CancellationToken cancellationToken = default);
    Task<string?> GetValidationErrorAsync(object value, CancellationToken cancellationToken = default);
}
