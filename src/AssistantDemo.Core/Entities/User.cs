using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class User : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? DisplayName { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public bool IsSystemUser { get; set; } = false;
    
    public DateTime? LastLoginAt { get; set; }
    
    public List<UserRole> UserRoles { get; set; } = new();
    
    public List<Conversation> Conversations { get; set; } = new();
    
    public List<UserTemplate> Templates { get; set; } = new();
    
    public List<ConversationFolder> ConversationFolders { get; set; } = new();

    public List<Document> Documents { get; set; } = new();

    // Additional navigation properties expected by Infrastructure
    public List<Message> Messages { get; set; } = new();
    public List<UserFeedback> UserFeedback { get; set; } = new();
    public List<CostTracking> CostTracking { get; set; } = new();
    public List<Telemetry> Telemetry { get; set; } = new();
    public List<IntentCache> IntentCache { get; set; } = new();
    public List<PlanCache> PlanCache { get; set; } = new();
    public List<ResponseCache> ResponseCache { get; set; } = new();
    public List<PerformanceMetric> PerformanceMetrics { get; set; } = new();
    public List<WorkflowExecution> WorkflowExecutions { get; set; } = new();
}
