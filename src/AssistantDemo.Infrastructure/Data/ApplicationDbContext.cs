using Microsoft.EntityFrameworkCore;
using AssistantDemo.Core.Entities;
using AssistantDemo.Core.Interfaces;
using System.Linq.Expressions;

namespace AssistantDemo.Infrastructure.Data;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // User Management
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<AssistantDemo.Core.Entities.Environment> Environments { get; set; }
    
    // AI and Workflow
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<SystemPrompt> SystemPrompts { get; set; }
    public DbSet<Workflow> Workflows { get; set; }
    public DbSet<WorkflowStep> WorkflowSteps { get; set; }
    public DbSet<WorkflowExecution> WorkflowExecutions { get; set; }
    public DbSet<ExecutionStep> ExecutionSteps { get; set; }
    
    // Tools and Knowledge
    public DbSet<MCPTool> MCPTools { get; set; }
    public DbSet<ToolFunction> ToolFunctions { get; set; }
    public DbSet<ToolPermission> ToolPermissions { get; set; }
    public DbSet<KnowledgeStore> KnowledgeStores { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<DocumentCollection> DocumentCollections { get; set; }
    
    // Analytics and Monitoring
    public DbSet<Telemetry> Telemetry { get; set; }
    public DbSet<PerformanceMetric> PerformanceMetrics { get; set; }
    public DbSet<CostTracking> CostTracking { get; set; }
    public DbSet<UserFeedback> UserFeedback { get; set; }
    
    // Caching and Optimization
    public DbSet<IntentCache> IntentCache { get; set; }
    public DbSet<PlanCache> PlanCache { get; set; }
    public DbSet<ResponseCache> ResponseCache { get; set; }
    
    // Templates and Configuration
    public DbSet<UserTemplate> UserTemplates { get; set; }
    public DbSet<TenantTemplate> TenantTemplates { get; set; }
    public DbSet<SystemConfiguration> SystemConfigurations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Apply all entity configurations from current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        
        // Configure global query filters for multi-tenancy
        ConfigureGlobalFilters(modelBuilder);
        
        // Configure indexes for performance
        ConfigureIndexes(modelBuilder);
    }

    private void ConfigureGlobalFilters(ModelBuilder modelBuilder)
    {
        // Apply soft delete filter for BaseEntity
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var falseConstant = Expression.Constant(false);
                var lambda = Expression.Lambda(Expression.Equal(property, falseConstant), parameter);
                
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }
    }

    private void ConfigureIndexes(ModelBuilder modelBuilder)
    {
        // User indexes
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
            
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
            
        // Conversation indexes
        modelBuilder.Entity<Conversation>()
            .HasIndex(c => new { c.UserId, c.CreatedAt });
            
        // Message indexes
        modelBuilder.Entity<Message>()
            .HasIndex(m => new { m.ConversationId, m.CreatedAt });
            
        // SystemPrompt indexes
        modelBuilder.Entity<SystemPrompt>()
            .HasIndex(sp => new { sp.Name, sp.Version });
            
        // Workflow indexes
        modelBuilder.Entity<Workflow>()
            .HasIndex(w => new { w.TenantId, w.IsActive });
            
        // MCPTool indexes
        modelBuilder.Entity<MCPTool>()
            .HasIndex(t => new { t.TenantId, t.IsActive });
            
        // KnowledgeStore indexes
        modelBuilder.Entity<KnowledgeStore>()
            .HasIndex(ks => new { ks.TenantId, ks.IsActive });
            
        // Cache indexes
        modelBuilder.Entity<IntentCache>()
            .HasIndex(ic => new { ic.UserInputHash, ic.TenantId });
            
        modelBuilder.Entity<PlanCache>()
            .HasIndex(pc => new { pc.IntentHash, pc.TenantId });
            
        // Performance indexes
        modelBuilder.Entity<PerformanceMetric>()
            .HasIndex(pm => new { pm.ServiceName, pm.CreatedAt });
            
        modelBuilder.Entity<Telemetry>()
            .HasIndex(t => new { t.UserId, t.CreatedAt });
    }
}
