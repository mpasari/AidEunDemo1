using System.ComponentModel.DataAnnotations;

namespace AssistantDemo.Core.Entities;

public class Tenant : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string Code { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    [MaxLength(100)]
    public string? Domain { get; set; }
    
    public Dictionary<string, string> Settings { get; set; } = new();
    
    public List<User> Users { get; set; } = new();
    
    public List<ToolConfiguration> ToolConfigurations { get; set; } = new();
    
    public List<TenantTemplate> Templates { get; set; } = new();
    
    public List<Conversation> Conversations { get; set; } = new();
    
    public List<DocumentCollection> DocumentCollections { get; set; } = new();

    // Additional navigation properties expected by Infrastructure
    public List<Workflow> Workflows { get; set; } = new();
    public List<WorkflowExecution> WorkflowExecutions { get; set; } = new();
    public List<UserTemplate> UserTemplates { get; set; } = new();
    public List<UserFeedback> UserFeedback { get; set; } = new();
    public List<CostTracking> CostTracking { get; set; } = new();
    public List<Telemetry> Telemetry { get; set; } = new();
    public List<SystemPrompt> SystemPrompts { get; set; } = new();
    public List<Role> Roles { get; set; } = new();
    public List<ResponseCache> ResponseCache { get; set; } = new();
    public List<PlanCache> PlanCache { get; set; } = new();
    public List<PerformanceMetric> PerformanceMetrics { get; set; } = new();
    public List<Environment> Environments { get; set; } = new();
    public List<IntentCache> IntentCache { get; set; } = new();
    public List<MCPTool> MCPTools { get; set; } = new();
    public List<KnowledgeStore> KnowledgeStores { get; set; } = new();
    public List<Document> Documents { get; set; } = new();
}
