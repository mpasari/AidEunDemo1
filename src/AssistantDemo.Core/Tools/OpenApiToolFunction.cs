using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.Core.Tools;

public class OpenApiToolFunction : IToolFunction
{
    public Guid Id { get; }
    public string Name { get; }
    public string Description { get; }
    public string Category { get; }
    public bool IsActive { get; set; }
    
    public IEnumerable<IToolParameter> Parameters { get; }
    public IToolParameter? ReturnType { get; }
    
    public string? Example { get; set; }
    public string? Documentation { get; set; }
    public Dictionary<string, object> Metadata { get; } = new();
    
    public bool RequiresAuthentication { get; set; }
    public bool IsAsync { get; set; } = true;
    public TimeSpan? Timeout { get; set; }
    
    public OpenApiToolFunction(
        Guid id,
        string name,
        string description,
        string category,
        IEnumerable<IToolParameter> parameters,
        IToolParameter? returnType)
    {
        Id = id;
        Name = name;
        Description = description;
        Category = category;
        Parameters = parameters;
        ReturnType = returnType;
        IsActive = true;
        IsAsync = true;
        Timeout = TimeSpan.FromSeconds(30);
        
        // Set default metadata
        Metadata["category"] = category;
        Metadata["createdAt"] = DateTime.UtcNow;
    }
    
    public async Task<bool> ValidateParametersAsync(Dictionary<string, object> parameters, CancellationToken cancellationToken = default)
    {
        foreach (var param in Parameters)
        {
            if (param.IsRequired && !parameters.ContainsKey(param.Name))
            {
                return false;
            }
            
            if (parameters.ContainsKey(param.Name))
            {
                var validationResult = await ValidateParameterAsync(param.Name, parameters[param.Name], cancellationToken);
                if (!validationResult.IsValid)
                {
                    return false;
                }
            }
        }
        
        return true;
    }
    
    public async Task<IToolParameterValidationResult> ValidateParameterAsync(string parameterName, object value, CancellationToken cancellationToken = default)
    {
        var parameter = Parameters.FirstOrDefault(p => p.Name == parameterName);
        if (parameter == null)
        {
            return new ToolParameterValidationResult
            {
                IsValid = false,
                ErrorMessage = $"Parameter '{parameterName}' not found",
                ParameterName = parameterName,
                Value = value
            };
        }
        
        var isValid = await parameter.IsValidAsync(value, cancellationToken);
        var errorMessage = isValid ? null : await parameter.GetValidationErrorAsync(value, cancellationToken);
        
        return new ToolParameterValidationResult
        {
            IsValid = isValid,
            ErrorMessage = errorMessage,
            ParameterName = parameterName,
            Value = value,
            ExpectedType = parameter.Type,
            ExpectedFormat = parameter.Format,
            ValidatedAt = DateTime.UtcNow,
            ValidationTime = TimeSpan.Zero
        };
    }
}
