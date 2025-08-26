using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class EnvironmentConfiguration : IEntityTypeConfiguration<AssistantDemo.Core.Entities.Environment>
{
    public void Configure(EntityTypeBuilder<AssistantDemo.Core.Entities.Environment> builder)
    {
        builder.ToTable("Environments");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .ValueGeneratedNever();
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(e => e.DisplayName)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(e => e.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(e => e.Type)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Development");
            
        builder.Property(e => e.Configuration)
            .IsRequired()
            .HasMaxLength(4000) // JSON string for environment configuration
            .IsUnicode(false);
            
        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(e => e.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(e => e.SortOrder)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(e => e.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(e => e.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(e => e.Tenant)
            .WithMany(t => t.Environments)
            .HasForeignKey(e => e.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(e => e.CreatedByUser)
            .WithMany()
            .HasForeignKey(e => e.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(e => e.UpdatedByUser)
            .WithMany()
            .HasForeignKey(e => e.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(e => new { e.Name, e.TenantId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(e => new { e.TenantId, e.Type });
        builder.HasIndex(e => new { e.TenantId, e.IsActive });
        builder.HasIndex(e => new { e.TenantId, e.IsDefault });
        builder.HasIndex(e => e.SortOrder);
        builder.HasIndex(e => e.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
