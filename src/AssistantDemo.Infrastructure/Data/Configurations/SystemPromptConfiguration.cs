using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class SystemPromptConfiguration : IEntityTypeConfiguration<SystemPrompt>
{
    public void Configure(EntityTypeBuilder<SystemPrompt> builder)
    {
        builder.ToTable("SystemPrompts");
        
        builder.HasKey(sp => sp.Id);
        
        builder.Property(sp => sp.Id)
            .ValueGeneratedNever();
        
        builder.Property(sp => sp.Name)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(sp => sp.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(sp => sp.Content)
            .IsRequired()
            .HasMaxLength(8000) // Large text for prompt content
            .IsUnicode();
            
        builder.Property(sp => sp.Version)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);
            
        builder.Property(sp => sp.Category)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode();
            
        builder.Property(sp => sp.Tags)
            .IsRequired(false)
            .HasMaxLength(500) // Comma-separated tags
            .IsUnicode();
            
        builder.Property(sp => sp.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(sp => sp.IsPublished)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(sp => sp.PublishedAt)
            .IsRequired(false);
            
        builder.Property(sp => sp.PublishedBy)
            .IsRequired(false);
            
        builder.Property(sp => sp.UsageCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(sp => sp.AverageRating)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(3, 2);
            
        builder.Property(sp => sp.FeedbackCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(sp => sp.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(sp => sp.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(sp => sp.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(sp => sp.Tenant)
            .WithMany(t => t.SystemPrompts)
            .HasForeignKey(sp => sp.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(sp => sp.CreatedByUser)
            .WithMany()
            .HasForeignKey(sp => sp.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(sp => sp.UpdatedByUser)
            .WithMany()
            .HasForeignKey(sp => sp.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(sp => sp.PublishedByUser)
            .WithMany()
            .HasForeignKey(sp => sp.PublishedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(sp => new { sp.Name, sp.Version, sp.TenantId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(sp => new { sp.TenantId, sp.Category });
        builder.HasIndex(sp => new { sp.TenantId, sp.IsActive });
        builder.HasIndex(sp => new { sp.TenantId, sp.IsPublished });
        builder.HasIndex(sp => sp.UsageCount);
        builder.HasIndex(sp => sp.AverageRating);
        builder.HasIndex(sp => sp.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(sp => !sp.IsDeleted);
    }
}
