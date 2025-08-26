using AssistantDemo.Core.Interfaces;

namespace AssistantDemo.Core.Tools;

public class ToolStatus : IToolStatus
{
    public bool IsHealthy { get; set; }
    public string Status { get; set; } = "Unknown";
    public DateTime LastChecked { get; set; }
    public DateTime LastHealthy { get; set; }
    
    public TimeSpan AverageResponseTime { get; set; }
    public int SuccessCount { get; set; }
    public int ErrorCount { get; set; }
    public decimal SuccessRate { get; set; }
    
    public int ActiveConnections { get; set; }
    public int QueuedRequests { get; set; }
    public decimal CpuUsage { get; set; }
    public decimal MemoryUsage { get; set; }
    
    public string? LastError { get; set; }
    public DateTime? LastErrorTime { get; set; }
    public int ConsecutiveErrors { get; set; }
    
    public Dictionary<string, object> Metrics { get; set; } = new();
    public IEnumerable<string> Warnings { get; set; } = Enumerable.Empty<string>();
}
