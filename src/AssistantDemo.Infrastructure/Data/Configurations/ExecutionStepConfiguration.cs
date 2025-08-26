using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class ExecutionStepConfiguration : IEntityTypeConfiguration<ExecutionStep>
{
    public void Configure(EntityTypeBuilder<ExecutionStep> builder)
    {
        builder.ToTable("ExecutionSteps");
        
        builder.HasKey(es => es.Id);
        
        builder.Property(es => es.Id)
            .ValueGeneratedNever();
        
        builder.Property(es => es.Name)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(es => es.StepType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(es => es.Order)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(es => es.Status)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Pending");
            
        builder.Property(es => es.StartedAt)
            .IsRequired(false);
            
        builder.Property(es => es.CompletedAt)
            .IsRequired(false);
            
        builder.Property(es => es.Duration)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 2);
            
        builder.Property(es => es.Input)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for step input
            .IsUnicode(false);
            
        builder.Property(es => es.Output)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for step output
            .IsUnicode(false);
            
        builder.Property(es => es.ErrorMessage)
            .IsRequired(false)
            .HasMaxLength(2000)
            .IsUnicode();
            
        builder.Property(es => es.ErrorCode)
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(es => es.RetryCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(es => es.MaxRetries)
            .IsRequired()
            .HasDefaultValue(3);
            
        builder.Property(es => es.TokensUsed)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(es => es.Cost)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 4);
            
        builder.Property(es => es.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for step metadata
            .IsUnicode(false);
            
        builder.Property(es => es.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(es => es.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(es => es.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        // Note: ExecutionStep is separate from WorkflowExecutionStep
        // The relationship should be configured in WorkflowExecutionConfiguration
            
        builder.HasOne(es => es.WorkflowStep)
            .WithMany()
            .HasForeignKey(es => es.WorkflowStepId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(es => es.Tool)
            .WithMany()
            .HasForeignKey(es => es.ToolId)
            .OnDelete(DeleteBehavior.SetNull);
            
        // Note: CreatedByUser and UpdatedByUser are handled by BaseEntity
        
        // Indexes
        builder.HasIndex(es => new { es.ExecutionId, es.Order });
        builder.HasIndex(es => new { es.ExecutionId, es.Status });
        builder.HasIndex(es => new { es.ExecutionId, es.StepType });
        builder.HasIndex(es => es.Status);
        builder.HasIndex(es => es.StepType);
        builder.HasIndex(es => es.Order);
        builder.HasIndex(es => es.StartedAt);
        builder.HasIndex(es => es.CompletedAt);
        builder.HasIndex(es => es.Duration);
        builder.HasIndex(es => es.RetryCount);
        builder.HasIndex(es => es.TokensUsed);
        builder.HasIndex(es => es.Cost);
        builder.HasIndex(es => es.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(es => !es.IsDeleted);
    }
}
