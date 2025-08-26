using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class UserTemplateConfiguration : IEntityTypeConfiguration<UserTemplate>
{
    public void Configure(EntityTypeBuilder<UserTemplate> builder)
    {
        builder.ToTable("UserTemplates");
        
        builder.HasKey(ut => ut.Id);
        
        builder.Property(ut => ut.Id)
            .ValueGeneratedNever();
        
        builder.Property(ut => ut.Name)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(ut => ut.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(ut => ut.TemplateType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(ut => ut.Configuration)
            .IsRequired()
            .HasMaxLength(4000) // JSON string for template configuration
            .IsUnicode(false);
            
        builder.Property(ut => ut.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(ut => ut.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(ut => ut.SortOrder)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(ut => ut.UsageCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(ut => ut.Tags)
            .IsRequired(false)
            .HasMaxLength(500) // Comma-separated tags
            .IsUnicode();
            
        builder.Property(ut => ut.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ut => ut.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ut => ut.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(ut => ut.Tenant)
            .WithMany(t => t.UserTemplates)
            .HasForeignKey(ut => ut.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(ut => ut.CreatedByUser)
            .WithMany()
            .HasForeignKey(ut => ut.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(ut => ut.UpdatedByUser)
            .WithMany()
            .HasForeignKey(ut => ut.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(ut => new { ut.Name, ut.TenantId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(ut => new { ut.TenantId, ut.TemplateType });
        builder.HasIndex(ut => new { ut.TenantId, ut.IsActive });
        builder.HasIndex(ut => new { ut.TenantId, ut.IsDefault });
        builder.HasIndex(ut => ut.SortOrder);
        builder.HasIndex(ut => ut.UsageCount);
        builder.HasIndex(ut => ut.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(ut => !ut.IsDeleted);
    }
}
