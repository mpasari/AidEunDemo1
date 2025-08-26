using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class UserFeedbackConfiguration : IEntityTypeConfiguration<UserFeedback>
{
    public void Configure(EntityTypeBuilder<UserFeedback> builder)
    {
        builder.ToTable("UserFeedback");
        
        builder.HasKey(uf => uf.Id);
        
        builder.Property(uf => uf.Id)
            .ValueGeneratedNever();
        
        builder.Property(uf => uf.FeedbackType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(uf => uf.Rating)
            .IsRequired()
            .HasPrecision(3, 2);
            
        builder.Property(uf => uf.Comment)
            .IsRequired(false)
            .HasMaxLength(2000)
            .IsUnicode();
            
        builder.Property(uf => uf.Category)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(uf => uf.Subcategory)
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(uf => uf.Severity)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Medium");
            
        builder.Property(uf => uf.Status)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Open");
            
        builder.Property(uf => uf.Priority)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Normal");
            
        builder.Property(uf => uf.AssignedTo)
            .IsRequired(false);
            
        builder.Property(uf => uf.Resolution)
            .IsRequired(false)
            .HasMaxLength(2000)
            .IsUnicode();
            
        builder.Property(uf => uf.ResolvedAt)
            .IsRequired(false);
            
        builder.Property(uf => uf.ResolvedBy)
            .IsRequired(false);
            
        builder.Property(uf => uf.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for additional feedback data
            .IsUnicode(false);
            
        builder.Property(uf => uf.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(uf => uf.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(uf => uf.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(uf => uf.Tenant)
            .WithMany(t => t.UserFeedback)
            .HasForeignKey(uf => uf.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(uf => uf.User)
            .WithMany(u => u.UserFeedback)
            .HasForeignKey(uf => uf.UserId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(uf => uf.Conversation)
            .WithMany()
            .HasForeignKey(uf => uf.ConversationId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(uf => uf.Message)
            .WithMany()
            .HasForeignKey(uf => uf.MessageId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(uf => uf.Workflow)
            .WithMany()
            .HasForeignKey(uf => uf.WorkflowId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(uf => uf.SystemPrompt)
            .WithMany()
            .HasForeignKey(uf => uf.SystemPromptId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(uf => uf.MCPTool)
            .WithMany()
            .HasForeignKey(uf => uf.ToolId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(uf => uf.AssignedToUser)
            .WithMany()
            .HasForeignKey(uf => uf.AssignedTo)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(uf => uf.ResolvedByUser)
            .WithMany()
            .HasForeignKey(uf => uf.ResolvedBy)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(uf => uf.CreatedByUser)
            .WithMany()
            .HasForeignKey(uf => uf.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(uf => uf.UpdatedByUser)
            .WithMany()
            .HasForeignKey(uf => uf.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(uf => new { uf.TenantId, uf.FeedbackType, uf.CreatedAt });
        builder.HasIndex(uf => new { uf.TenantId, uf.Category, uf.CreatedAt });
        builder.HasIndex(uf => new { uf.TenantId, uf.Status, uf.CreatedAt });
        builder.HasIndex(uf => new { uf.TenantId, uf.Priority, uf.CreatedAt });
        builder.HasIndex(uf => new { uf.TenantId, uf.Severity, uf.CreatedAt });
        builder.HasIndex(uf => new { uf.UserId, uf.CreatedAt });
        builder.HasIndex(uf => new { uf.AssignedTo, uf.Status });
        builder.HasIndex(uf => uf.Rating);
        builder.HasIndex(uf => uf.Status);
        builder.HasIndex(uf => uf.Priority);
        builder.HasIndex(uf => uf.Severity);
        builder.HasIndex(uf => uf.CreatedAt);
        builder.HasIndex(uf => uf.ResolvedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(uf => !uf.IsDeleted);
    }
}
