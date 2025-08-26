using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");
        
        builder.HasKey(t => t.Id);
        
        builder.Property(t => t.Id)
            .ValueGeneratedNever();
        
        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(t => t.DisplayName)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(t => t.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(t => t.Domain)
            .IsRequired(false)
            .HasMaxLength(255)
            .IsUnicode(false);
            
        builder.Property(t => t.ConnectionString)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode(false);
            
        builder.Property(t => t.Settings)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for tenant-specific settings
            .IsUnicode(false);
            
        builder.Property(t => t.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(t => t.SubscriptionTier)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);
            
        builder.Property(t => t.MaxUsers)
            .IsRequired()
            .HasDefaultValue(100);
            
        builder.Property(t => t.MaxStorageGB)
            .IsRequired()
            .HasDefaultValue(100);
            
        builder.Property(t => t.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(t => t.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(t => t.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(t => t.CreatedByUser)
            .WithMany()
            .HasForeignKey(t => t.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(t => t.UpdatedByUser)
            .WithMany()
            .HasForeignKey(t => t.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(t => t.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(t => t.Domain)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0 AND [Domain] IS NOT NULL");
            
        builder.HasIndex(t => t.IsActive);
        builder.HasIndex(t => t.SubscriptionTier);
        builder.HasIndex(t => t.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(t => !t.IsDeleted);
    }
}
