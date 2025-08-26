namespace AssistantDemo.Core.Interfaces;

public interface IToolResult
{
    bool IsSuccess { get; }
    object? Data { get; }
    string? ErrorMessage { get; }
    Exception? Exception { get; }
    
    // Execution metadata
    DateTime ExecutedAt { get; }
    TimeSpan ExecutionTime { get; }
    int TokenUsage { get; }
    decimal Cost { get; }
    
    // Result metadata
    string? ContentType { get; }
    long? ContentLength { get; }
    Dictionary<string, object> Metadata { get; }
    
    // Helper methods
    T? GetData<T>();
    bool HasData { get; }
    bool HasError { get; }
}
