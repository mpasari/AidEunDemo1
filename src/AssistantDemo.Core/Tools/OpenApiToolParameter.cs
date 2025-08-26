using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.Core.Tools;

public class OpenApiToolParameter : IToolParameter
{
    public string Name { get; }
    public string Description { get; }
    public string Type { get; }
    public bool IsRequired { get; }
    public object? DefaultValue { get; }
    
    public string? Pattern { get; set; }
    public object? Minimum { get; set; }
    public object? Maximum { get; set; }
    public int? MinLength { get; set; }
    public int? MaxLength { get; set; }
    public IEnumerable<object>? AllowedValues { get; set; }
    
    public string? Format { get; set; }
    public string? Example { get; set; }
    public Dictionary<string, object> Metadata { get; } = new();
    
    public OpenApiToolParameter(
        string name,
        string description,
        string type,
        bool isRequired,
        object? defaultValue)
    {
        Name = name;
        Description = description;
        Type = type;
        IsRequired = isRequired;
        DefaultValue = defaultValue;
        
        // Set default metadata
        Metadata["createdAt"] = DateTime.UtcNow;
        Metadata["openApiType"] = type;
    }
    
    public async Task<bool> IsValidAsync(object value, CancellationToken cancellationToken = default)
    {
        if (value == null)
            return !IsRequired;
        
        try
        {
            // Type validation
            if (!IsTypeValid(value))
                return false;
            
            // Pattern validation
            if (!string.IsNullOrEmpty(Pattern) && value is string stringValue)
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(stringValue, Pattern))
                    return false;
            }
            
            // Length validation
            if (value is string strValue)
            {
                if (MinLength.HasValue && strValue.Length < MinLength.Value)
                    return false;
                    
                if (MaxLength.HasValue && strValue.Length > MaxLength.Value)
                    return false;
            }
            
            // Numeric validation
            if (value is IComparable comparable)
            {
                if (Minimum != null && comparable.CompareTo(Minimum) < 0)
                    return false;
                    
                if (Maximum != null && comparable.CompareTo(Maximum) > 0)
                    return false;
            }
            
            // Allowed values validation
            if (AllowedValues != null && !AllowedValues.Contains(value))
                return false;
            
            return true;
        }
        catch
        {
            return false;
        }
    }
    
    public async Task<string?> GetValidationErrorAsync(object value, CancellationToken cancellationToken = default)
    {
        if (await IsValidAsync(value, cancellationToken))
            return null;
        
        if (value == null && IsRequired)
            return $"Parameter '{Name}' is required";
        
        if (value != null && !IsTypeValid(value))
            return $"Parameter '{Name}' must be of type {Type}";
        
        if (value is string strValue)
        {
            if (MinLength.HasValue && strValue.Length < MinLength.Value)
                return $"Parameter '{Name}' must be at least {MinLength.Value} characters long";
                
            if (MaxLength.HasValue && strValue.Length > MaxLength.Value)
                return $"Parameter '{Name}' must be no more than {MaxLength.Value} characters long";
        }
        
        if (value is IComparable comparable)
        {
            if (Minimum != null && comparable.CompareTo(Minimum) < 0)
                return $"Parameter '{Name}' must be at least {Minimum}";
                
            if (Maximum != null && comparable.CompareTo(Maximum) > 0)
                return $"Parameter '{Name}' must be no more than {Maximum}";
        }
        
        if (AllowedValues != null && !AllowedValues.Contains(value))
            return $"Parameter '{Name}' must be one of: {string.Join(", ", AllowedValues)}";
        
        return $"Parameter '{Name}' has an invalid value";
    }
    
    private bool IsTypeValid(object value)
    {
        return Type.ToLowerInvariant() switch
        {
            "string" => value is string,
            "integer" => value is int or long or short or byte,
            "number" => value is int or long or short or byte or float or double or decimal,
            "boolean" => value is bool,
            "array" => value is System.Collections.IEnumerable && value is not string,
            "object" => true,
            _ => true // Unknown types are considered valid
        };
    }
}
