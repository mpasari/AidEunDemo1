using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class WorkflowExecutionConfiguration : IEntityTypeConfiguration<WorkflowExecution>
{
    public void Configure(EntityTypeBuilder<WorkflowExecution> builder)
    {
        builder.ToTable("WorkflowExecutions");
        
        builder.HasKey(we => we.Id);
        
        builder.Property(we => we.Id)
            .ValueGeneratedNever();
        
        builder.Property(we => we.Status)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Pending");
            
        builder.Property(we => we.ExecutionType)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Manual");
            
        builder.Property(we => we.Priority)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Normal");
            
        builder.Property(we => we.StartedAt)
            .IsRequired(false);
            
        builder.Property(we => we.CompletedAt)
            .IsRequired(false);
            
        builder.Property(we => we.CancelledAt)
            .IsRequired(false);
            
        builder.Property(we => we.CancelledBy)
            .IsRequired(false);
            
        builder.Property(we => we.TimeoutAt)
            .IsRequired(false);
            
        builder.Property(we => we.EstimatedDuration)
            .IsRequired()
            .HasDefaultValue(0)
            .HasPrecision(10, 2);
            
        builder.Property(we => we.ActualDuration)
            .IsRequired()
            .HasDefaultValue(0)
            .HasPrecision(10, 2);
            
        builder.Property(we => we.Progress)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(5, 2);
            
        builder.Property(we => we.StepCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(we => we.CompletedSteps)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(we => we.FailedSteps)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(we => we.SkippedSteps)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(we => we.TotalTokens)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(we => we.TotalCost)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 4);
            
        builder.Property(we => we.ErrorMessage)
            .IsRequired(false)
            .HasMaxLength(2000)
            .IsUnicode();
            
        builder.Property(we => we.ErrorCode)
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(we => we.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for execution metadata
            .IsUnicode(false);
            
        builder.Property(we => we.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(we => we.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(we => we.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(we => we.Tenant)
            .WithMany(t => t.WorkflowExecutions)
            .HasForeignKey(we => we.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(we => we.User)
            .WithMany(u => u.WorkflowExecutions)
            .HasForeignKey(we => we.UserId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(we => we.Workflow)
            .WithMany(w => w.Executions)
            .HasForeignKey(we => we.WorkflowId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(we => we.Conversation)
            .WithMany()
            .HasForeignKey(we => we.ConversationId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(we => we.CancelledByUser)
            .WithMany()
            .HasForeignKey(we => we.CancelledBy)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(we => we.CreatedByUser)
            .WithMany()
            .HasForeignKey(we => we.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(we => we.UpdatedByUser)
            .WithMany()
            .HasForeignKey(we => we.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(we => new { we.TenantId, we.Status, we.CreatedAt });
        builder.HasIndex(we => new { we.TenantId, we.WorkflowId, we.CreatedAt });
        builder.HasIndex(we => new { we.UserId, we.Status, we.CreatedAt });
        builder.HasIndex(we => new { we.WorkflowId, we.Status, we.CreatedAt });
        builder.HasIndex(we => we.Status);
        builder.HasIndex(we => we.ExecutionType);
        builder.HasIndex(we => we.Priority);
        builder.HasIndex(we => we.StartedAt);
        builder.HasIndex(we => we.CompletedAt);
        builder.HasIndex(we => we.CancelledAt);
        builder.HasIndex(we => we.TimeoutAt);
        builder.HasIndex(we => we.Progress);
        builder.HasIndex(we => we.StepCount);
        builder.HasIndex(we => we.CompletedSteps);
        builder.HasIndex(we => we.FailedSteps);
        builder.HasIndex(we => we.TotalTokens);
        builder.HasIndex(we => we.TotalCost);
        builder.HasIndex(we => we.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(we => !we.IsDeleted);
    }
}
