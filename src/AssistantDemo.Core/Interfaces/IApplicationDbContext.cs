using Microsoft.EntityFrameworkCore;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Core.Interfaces;

public interface IApplicationDbContext
{
    // User Management
    DbSet<User> Users { get; set; }
    DbSet<Role> Roles { get; set; }
    DbSet<UserRole> UserRoles { get; set; }
    DbSet<Tenant> Tenants { get; set; }
    DbSet<AssistantDemo.Core.Entities.Environment> Environments { get; set; }
    
    // AI and Workflow
    DbSet<Conversation> Conversations { get; set; }
    DbSet<Message> Messages { get; set; }
    DbSet<SystemPrompt> SystemPrompts { get; set; }
    DbSet<Workflow> Workflows { get; set; }
    DbSet<WorkflowStep> WorkflowSteps { get; set; }
    DbSet<WorkflowExecution> WorkflowExecutions { get; set; }
    DbSet<ExecutionStep> ExecutionSteps { get; set; }
    
    // Tools and Knowledge
    DbSet<MCPTool> MCPTools { get; set; }
    DbSet<ToolFunction> ToolFunctions { get; set; }
    DbSet<ToolPermission> ToolPermissions { get; set; }
    DbSet<KnowledgeStore> KnowledgeStores { get; set; }
    DbSet<Document> Documents { get; set; }
    DbSet<DocumentCollection> DocumentCollections { get; set; }
    
    // Analytics and Monitoring
    DbSet<Telemetry> Telemetry { get; set; }
    DbSet<PerformanceMetric> PerformanceMetrics { get; set; }
    DbSet<CostTracking> CostTracking { get; set; }
    DbSet<UserFeedback> UserFeedback { get; set; }
    
    // Caching and Optimization
    DbSet<IntentCache> IntentCache { get; set; }
    DbSet<PlanCache> PlanCache { get; set; }
    DbSet<ResponseCache> ResponseCache { get; set; }
    
    // Templates and Configuration
    DbSet<UserTemplate> UserTemplates { get; set; }
    DbSet<TenantTemplate> TenantTemplates { get; set; }
    DbSet<SystemConfiguration> SystemConfigurations { get; set; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    int SaveChanges();
}
