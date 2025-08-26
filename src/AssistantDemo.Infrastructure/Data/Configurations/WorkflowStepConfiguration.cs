using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class WorkflowStepConfiguration : IEntityTypeConfiguration<WorkflowStep>
{
    public void Configure(EntityTypeBuilder<WorkflowStep> builder)
    {
        builder.ToTable("WorkflowSteps");
        
        builder.HasKey(ws => ws.Id);
        
        builder.Property(ws => ws.Id)
            .ValueGeneratedNever();
        
        builder.Property(ws => ws.Name)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(ws => ws.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(ws => ws.StepType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(ws => ws.Order)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(ws => ws.Configuration)
            .IsRequired()
            .HasMaxLength(4000) // JSON string for step configuration
            .IsUnicode(false);
            
        builder.Property(ws => ws.Conditions)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for step conditions
            .IsUnicode(false);
            
        builder.Property(ws => ws.Actions)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for step actions
            .IsUnicode(false);
            
        builder.Property(ws => ws.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(ws => ws.IsRequired)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(ws => ws.TimeoutSeconds)
            .IsRequired()
            .HasDefaultValue(300);
            
        builder.Property(ws => ws.RetryCount)
            .IsRequired()
            .HasDefaultValue(3);
            
        builder.Property(ws => ws.RetryDelaySeconds)
            .IsRequired()
            .HasDefaultValue(5);
            
        builder.Property(ws => ws.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ws => ws.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ws => ws.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(ws => ws.Workflow)
            .WithMany(w => w.Steps)
            .HasForeignKey(ws => ws.WorkflowId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(ws => ws.Tool)
            .WithMany()
            .HasForeignKey(ws => ws.ToolId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(ws => ws.CreatedByUser)
            .WithMany()
            .HasForeignKey(ws => ws.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(ws => ws.UpdatedByUser)
            .WithMany()
            .HasForeignKey(ws => ws.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(ws => new { ws.WorkflowId, ws.Order });
        builder.HasIndex(ws => new { ws.WorkflowId, ws.IsActive });
        builder.HasIndex(ws => new { ws.WorkflowId, ws.StepType });
        builder.HasIndex(ws => ws.StepType);
        builder.HasIndex(ws => ws.Order);
        builder.HasIndex(ws => ws.IsRequired);
        builder.HasIndex(ws => ws.TimeoutSeconds);
        builder.HasIndex(ws => ws.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(ws => !ws.IsDeleted);
    }
}
