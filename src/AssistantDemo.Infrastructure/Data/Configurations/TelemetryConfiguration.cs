using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class TelemetryConfiguration : IEntityTypeConfiguration<Telemetry>
{
    public void Configure(EntityTypeBuilder<Telemetry> builder)
    {
        builder.ToTable("Telemetry");
        
        builder.HasKey(t => t.Id);
        
        builder.Property(t => t.Id)
            .ValueGeneratedNever();
        
        builder.Property(t => t.EventType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(t => t.EventName)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(false);
            
        builder.Property(t => t.SessionId)
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(t => t.ConversationId)
            .IsRequired(false);
            
        builder.Property(t => t.WorkflowId)
            .IsRequired(false);
            
        builder.Property(t => t.ExecutionId)
            .IsRequired(false);
            
        builder.Property(t => t.StepId)
            .IsRequired(false);
            
        builder.Property(t => t.ToolId)
            .IsRequired(false);
            
        builder.Property(t => t.LLMProvider)
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(t => t.LLMModel)
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(t => t.TokensUsed)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(t => t.Cost)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 4);
            
        builder.Property(t => t.ProcessingTime)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 2);
            
        builder.Property(t => t.Status)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Success");
            
        builder.Property(t => t.ErrorMessage)
            .IsRequired(false)
            .HasMaxLength(2000)
            .IsUnicode();
            
        builder.Property(t => t.ErrorCode)
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(t => t.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for additional telemetry data
            .IsUnicode(false);
            
        builder.Property(t => t.Timestamp)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(t => t.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(t => t.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(t => t.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(t => t.Tenant)
            .WithMany(tenant => tenant.Telemetry)
            .HasForeignKey(t => t.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(t => t.User)
            .WithMany(u => u.Telemetry)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(t => t.Conversation)
            .WithMany()
            .HasForeignKey(t => t.ConversationId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(t => t.Workflow)
            .WithMany()
            .HasForeignKey(t => t.WorkflowId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(t => t.MCPTool)
            .WithMany()
            .HasForeignKey(t => t.ToolId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Indexes
        builder.HasIndex(t => new { t.TenantId, t.EventType, t.Timestamp });
        builder.HasIndex(t => new { t.TenantId, t.EventName, t.Timestamp });
        builder.HasIndex(t => new { t.UserId, t.Timestamp });
        builder.HasIndex(t => new { t.SessionId, t.Timestamp });
        builder.HasIndex(t => new { t.ConversationId, t.Timestamp });
        builder.HasIndex(t => new { t.WorkflowId, t.Timestamp });
        builder.HasIndex(t => new { t.ExecutionId, t.Timestamp });
        builder.HasIndex(t => new { t.StepId, t.Timestamp });
        builder.HasIndex(t => new { t.ToolId, t.Timestamp });
        builder.HasIndex(t => t.LLMProvider);
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.ProcessingTime);
        builder.HasIndex(t => t.TokensUsed);
        builder.HasIndex(t => t.Cost);
        builder.HasIndex(t => t.Timestamp);
        builder.HasIndex(t => t.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(t => !t.IsDeleted);
    }
}
