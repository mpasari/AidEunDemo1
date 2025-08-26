using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("Conversations");
        
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Id)
            .ValueGeneratedNever();
        
        builder.Property(c => c.Title)
            .IsRequired()
            .HasMaxLength(500)
            .IsUnicode();
            
        builder.Property(c => c.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(c => c.Status)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Active");
            
        builder.Property(c => c.Type)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Chat");
            
        builder.Property(c => c.Folder)
            .IsRequired(false)
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(c => c.IsPinned)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(c => c.IsFavorite)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(c => c.IsArchived)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(c => c.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for conversation metadata
            .IsUnicode(false);
            
        builder.Property(c => c.LastMessageAt)
            .IsRequired(false);
            
        builder.Property(c => c.MessageCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(c => c.TotalTokens)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(c => c.TotalCost)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 4);
            
        builder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(c => c.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(c => c.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(c => c.User)
            .WithMany(u => u.Conversations)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(c => c.Tenant)
            .WithMany(t => t.Conversations)
            .HasForeignKey(c => c.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(c => c.CreatedByUser)
            .WithMany()
            .HasForeignKey(c => c.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(c => c.UpdatedByUser)
            .WithMany()
            .HasForeignKey(c => c.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(c => new { c.UserId, c.CreatedAt });
        builder.HasIndex(c => new { c.TenantId, c.Status });
        builder.HasIndex(c => new { c.UserId, c.IsPinned });
        builder.HasIndex(c => new { c.UserId, c.IsFavorite });
        builder.HasIndex(c => new { c.UserId, c.IsArchived });
        builder.HasIndex(c => new { c.UserId, c.Folder });
        builder.HasIndex(c => c.LastMessageAt);
        builder.HasIndex(c => c.MessageCount);
        builder.HasIndex(c => c.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}
