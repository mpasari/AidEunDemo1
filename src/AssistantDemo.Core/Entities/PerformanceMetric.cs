using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class PerformanceMetric : BaseEntity
{
    public string ServiceName { get; set; } = string.Empty;
    public string OperationName { get; set; } = string.Empty;
    public string MetricType { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public string Unit { get; set; } = string.Empty;
    public Dictionary<string, object>? Dimensions { get; set; }
    public DateTime Timestamp { get; set; }
    public string Interval { get; set; } = "Instant";
    public string Source { get; set; } = string.Empty;
    
    // Additional properties expected by Infrastructure
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}
