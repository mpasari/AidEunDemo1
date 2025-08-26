using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class ConversationMessageConfiguration : IEntityTypeConfiguration<ConversationMessage>
{
    public void Configure(EntityTypeBuilder<ConversationMessage> builder)
    {
        builder.ToTable("ConversationMessages");
        
        builder.HasKey(m => m.Id);
        
        builder.Property(m => m.Id)
            .ValueGeneratedNever();
        
        builder.Property(m => m.Content)
            .IsRequired()
            .HasMaxLength(8000) // Large text for message content
            .IsUnicode();
            
        builder.Property(m => m.Type)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("User");
            
        builder.Property(m => m.Role)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("User");
            
        builder.Property(m => m.TokenCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(m => m.Cost)
            .IsRequired(false)
            .HasPrecision(10, 4);
            
        builder.Property(m => m.ProcessingTime)
            .IsRequired(false);
            
        builder.Property(m => m.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for message metadata
            .IsUnicode(false);
            
        builder.Property(m => m.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(m => m.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(m => m.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(m => m.Conversation)
            .WithMany(c => c.Messages)
            .HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(m => m.ExecutionPlan)
            .WithMany()
            .HasForeignKey(m => m.ExecutionPlanId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(m => new { m.ConversationId, m.CreatedAt });
        builder.HasIndex(m => m.Type);
        builder.HasIndex(m => m.Role);
        builder.HasIndex(m => m.ExecutionPlanId);
        builder.HasIndex(m => m.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(m => !m.IsDeleted);
    }
}
