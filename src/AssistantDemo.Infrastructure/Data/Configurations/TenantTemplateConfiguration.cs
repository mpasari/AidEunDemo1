using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class TenantTemplateConfiguration : IEntityTypeConfiguration<TenantTemplate>
{
    public void Configure(EntityTypeBuilder<TenantTemplate> builder)
    {
        builder.ToTable("TenantTemplates");
        
        builder.HasKey(tt => tt.Id);
        
        builder.Property(tt => tt.Id)
            .ValueGeneratedNever();
        
        builder.Property(tt => tt.Name)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(tt => tt.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(tt => tt.TemplateType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(tt => tt.Configuration)
            .IsRequired()
            .HasMaxLength(4000) // JSON string for template configuration
            .IsUnicode(false);
            
        builder.Property(tt => tt.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(tt => tt.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(tt => tt.SortOrder)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(tt => tt.UsageCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(tt => tt.Tags)
            .IsRequired(false)
            .HasMaxLength(500) // Comma-separated tags
            .IsUnicode();
            
        builder.Property(tt => tt.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(tt => tt.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(tt => tt.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(tt => tt.CreatedByUser)
            .WithMany()
            .HasForeignKey(tt => tt.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(tt => tt.UpdatedByUser)
            .WithMany()
            .HasForeignKey(tt => tt.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(tt => new { tt.Name, tt.TemplateType })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(tt => tt.TemplateType);
        builder.HasIndex(tt => tt.IsActive);
        builder.HasIndex(tt => tt.IsDefault);
        builder.HasIndex(tt => tt.SortOrder);
        builder.HasIndex(tt => tt.UsageCount);
        builder.HasIndex(tt => tt.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(tt => !tt.IsDeleted);
    }
}
