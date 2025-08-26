using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class SystemConfigurationConfiguration : IEntityTypeConfiguration<SystemConfiguration>
{
    public void Configure(EntityTypeBuilder<SystemConfiguration> builder)
    {
        builder.ToTable("SystemConfigurations");
        
        builder.HasKey(sc => sc.Id);
        
        builder.Property(sc => sc.Id)
            .ValueGeneratedNever();
        
        builder.Property(sc => sc.Key)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(false);
            
        builder.Property(sc => sc.Value)
            .IsRequired()
            .HasMaxLength(4000) // Large text for configuration value
            .IsUnicode();
            
        builder.Property(sc => sc.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(sc => sc.DataType)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("String");
            
        builder.Property(sc => sc.IsEncrypted)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(sc => sc.IsReadOnly)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(sc => sc.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(sc => sc.Category)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false)
            .HasDefaultValue("General");
            
        builder.Property(sc => sc.Subcategory)
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(sc => sc.ValidationRules)
            .IsRequired(false)
            .HasMaxLength(1000) // JSON string for validation rules
            .IsUnicode(false);
            
        builder.Property(sc => sc.DefaultValue)
            .IsRequired(false)
            .HasMaxLength(4000)
            .IsUnicode();
            
        builder.Property(sc => sc.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(sc => sc.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(sc => sc.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(sc => sc.CreatedByUser)
            .WithMany()
            .HasForeignKey(sc => sc.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(sc => sc.UpdatedByUser)
            .WithMany()
            .HasForeignKey(sc => sc.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(sc => sc.Key)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(sc => new { sc.Category, sc.Subcategory });
        builder.HasIndex(sc => new { sc.Category, sc.IsActive });
        builder.HasIndex(sc => sc.DataType);
        builder.HasIndex(sc => sc.IsEncrypted);
        builder.HasIndex(sc => sc.IsReadOnly);
        builder.HasIndex(sc => sc.IsActive);
        builder.HasIndex(sc => sc.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(sc => !sc.IsDeleted);
    }
}
