using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.Core.Tools;

public class ToolResult : IToolResult
{
    public bool IsSuccess { get; set; }
    public object? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public Exception? Exception { get; set; }
    
    public DateTime ExecutedAt { get; set; }
    public TimeSpan ExecutionTime { get; set; }
    public int TokenUsage { get; set; }
    public decimal Cost { get; set; }
    
    public string? ContentType { get; set; }
    public long? ContentLength { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
    
    public T? GetData<T>()
    {
        if (Data == null)
            return default;
            
        try
        {
            if (Data is T typedData)
                return typedData;
                
            // Try to convert if possible
            if (typeof(T) == typeof(string))
                return (T)(object)Data.ToString()!;
                
            if (typeof(T).IsAssignableFrom(Data.GetType()))
                return (T)Data;
                
            return default;
        }
        catch
        {
            return default;
        }
    }
    
    public bool HasData => Data != null;
    public bool HasError => !IsSuccess || !string.IsNullOrEmpty(ErrorMessage) || Exception != null;
}
