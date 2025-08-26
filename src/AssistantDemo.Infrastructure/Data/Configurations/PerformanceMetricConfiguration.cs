using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class PerformanceMetricConfiguration : IEntityTypeConfiguration<PerformanceMetric>
{
    public void Configure(EntityTypeBuilder<PerformanceMetric> builder)
    {
        builder.ToTable("PerformanceMetrics");
        
        builder.HasKey(pm => pm.Id);
        
        builder.Property(pm => pm.Id)
            .ValueGeneratedNever();
        
        builder.Property(pm => pm.ServiceName)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(pm => pm.OperationName)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(false);
            
        builder.Property(pm => pm.MetricType)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);
            
        builder.Property(pm => pm.Value)
            .IsRequired()
            .HasPrecision(18, 6);
            
        builder.Property(pm => pm.Unit)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);
            
        builder.Property(pm => pm.Dimensions)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for metric dimensions
            .IsUnicode(false);
            
        builder.Property(pm => pm.Timestamp)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(pm => pm.Interval)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Instant");
            
        builder.Property(pm => pm.Source)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(pm => pm.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(pm => pm.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(pm => pm.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(pm => pm.Tenant)
            .WithMany(t => t.PerformanceMetrics)
            .HasForeignKey(pm => pm.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(pm => pm.User)
            .WithMany(u => u.PerformanceMetrics)
            .HasForeignKey(pm => pm.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes
        builder.HasIndex(pm => new { pm.ServiceName, pm.OperationName, pm.Timestamp });
        builder.HasIndex(pm => new { pm.TenantId, pm.ServiceName });
        builder.HasIndex(pm => new { pm.TenantId, pm.MetricType });
        builder.HasIndex(pm => new { pm.TenantId, pm.Interval });
        builder.HasIndex(pm => pm.MetricType);
        builder.HasIndex(pm => pm.Value);
        builder.HasIndex(pm => pm.Timestamp);
        builder.HasIndex(pm => pm.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(pm => !pm.IsDeleted);
    }
}
