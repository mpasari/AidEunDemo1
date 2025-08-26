using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class CostTrackingConfiguration : IEntityTypeConfiguration<CostTracking>
{
    public void Configure(EntityTypeBuilder<CostTracking> builder)
    {
        builder.ToTable("CostTracking");
        
        builder.HasKey(ct => ct.Id);
        
        builder.Property(ct => ct.Id)
            .ValueGeneratedNever();
        
        builder.Property(ct => ct.ServiceName)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(ct => ct.OperationName)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(false);
            
        builder.Property(ct => ct.LLMProvider)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(ct => ct.LLMModel)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(ct => ct.TokensUsed)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(ct => ct.InputTokens)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(ct => ct.OutputTokens)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(ct => ct.CostPer1KInputTokens)
            .IsRequired()
            .HasPrecision(10, 6);
            
        builder.Property(ct => ct.CostPer1KOutputTokens)
            .IsRequired()
            .HasPrecision(10, 6);
            
        builder.Property(ct => ct.InputCost)
            .IsRequired()
            .HasPrecision(10, 6);
            
        builder.Property(ct => ct.OutputCost)
            .IsRequired()
            .HasPrecision(10, 6);
            
        builder.Property(ct => ct.TotalCost)
            .IsRequired()
            .HasPrecision(10, 6);
            
        builder.Property(ct => ct.Currency)
            .IsRequired()
            .HasMaxLength(3)
            .IsUnicode(false)
            .HasDefaultValue("USD");
            
        builder.Property(ct => ct.ExchangeRate)
            .IsRequired()
            .HasPrecision(10, 6)
            .HasDefaultValue(1.0);
            
        builder.Property(ct => ct.ProcessingTime)
            .IsRequired()
            .HasPrecision(10, 2);
            
        builder.Property(ct => ct.Status)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Success");
            
        builder.Property(ct => ct.ErrorMessage)
            .IsRequired(false)
            .HasMaxLength(2000)
            .IsUnicode();
            
        builder.Property(ct => ct.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for additional cost data
            .IsUnicode(false);
            
        builder.Property(ct => ct.Timestamp)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ct => ct.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ct => ct.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ct => ct.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(ct => ct.Tenant)
            .WithMany(t => t.CostTracking)
            .HasForeignKey(ct => ct.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(ct => ct.User)
            .WithMany(u => u.CostTracking)
            .HasForeignKey(ct => ct.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(ct => ct.Conversation)
            .WithMany()
            .HasForeignKey(ct => ct.ConversationId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(ct => ct.Workflow)
            .WithMany()
            .HasForeignKey(ct => ct.WorkflowId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(ct => ct.Execution)
            .WithMany()
            .HasForeignKey(ct => ct.ExecutionId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(ct => ct.Step)
            .WithMany()
            .HasForeignKey(ct => ct.StepId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(ct => ct.MCPTool)
            .WithMany()
            .HasForeignKey(ct => ct.ToolId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Indexes
        builder.HasIndex(ct => new { ct.TenantId, ct.ServiceName, ct.Timestamp });
        builder.HasIndex(ct => new { ct.TenantId, ct.LLMProvider, ct.Timestamp });
        builder.HasIndex(ct => new { ct.TenantId, ct.OperationName, ct.Timestamp });
        builder.HasIndex(ct => new { ct.UserId, ct.Timestamp });
        builder.HasIndex(ct => new { ct.ConversationId, ct.Timestamp });
        builder.HasIndex(ct => new { ct.WorkflowId, ct.Timestamp });
        builder.HasIndex(ct => new { ct.ExecutionId, ct.Timestamp });
        builder.HasIndex(ct => new { ct.StepId, ct.Timestamp });
        builder.HasIndex(ct => new { ct.ToolId, ct.Timestamp });
        builder.HasIndex(ct => ct.LLMModel);
        builder.HasIndex(ct => ct.TokensUsed);
        builder.HasIndex(ct => ct.TotalCost);
        builder.HasIndex(ct => ct.Currency);
        builder.HasIndex(ct => ct.Status);
        builder.HasIndex(ct => ct.ProcessingTime);
        builder.HasIndex(ct => ct.Timestamp);
        builder.HasIndex(ct => ct.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(ct => !ct.IsDeleted);
    }
}
