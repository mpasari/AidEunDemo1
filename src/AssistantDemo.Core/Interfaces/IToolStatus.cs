namespace AssistantDemo.Core.Interfaces;

public interface IToolStatus
{
    bool IsHealthy { get; }
    string Status { get; } // Healthy, Degraded, Unhealthy, Unknown
    DateTime LastChecked { get; }
    DateTime LastHealthy { get; }
    
    // Performance metrics
    TimeSpan AverageResponseTime { get; }
    int SuccessCount { get; }
    int ErrorCount { get; }
    decimal SuccessRate { get; }
    
    // Resource usage
    int ActiveConnections { get; }
    int QueuedRequests { get; }
    decimal CpuUsage { get; }
    decimal MemoryUsage { get; }
    
    // Error information
    string? LastError { get; }
    DateTime? LastErrorTime { get; }
    int ConsecutiveErrors { get; }
    
    // Status metadata
    Dictionary<string, object> Metrics { get; }
    IEnumerable<string> Warnings { get; }
}
