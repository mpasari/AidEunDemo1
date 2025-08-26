namespace AssistantDemo.Core.Interfaces;

public interface IToolFunction
{
    Guid Id { get; }
    string Name { get; }
    string Description { get; }
    string Category { get; }
    bool IsActive { get; }
    
    // Function parameters
    IEnumerable<IToolParameter> Parameters { get; }
    IToolParameter? ReturnType { get; }
    
    // Function metadata
    string? Example { get; }
    string? Documentation { get; }
    Dictionary<string, object> Metadata { get; }
    
    // Function capabilities
    bool RequiresAuthentication { get; }
    bool IsAsync { get; }
    TimeSpan? Timeout { get; }
    
    // Function validation
    Task<bool> ValidateParametersAsync(Dictionary<string, object> parameters, CancellationToken cancellationToken = default);
    Task<IToolParameterValidationResult> ValidateParameterAsync(string parameterName, object value, CancellationToken cancellationToken = default);
}
