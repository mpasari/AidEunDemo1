using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class MCPToolConfiguration : IEntityTypeConfiguration<MCPTool>
{
    public void Configure(EntityTypeBuilder<MCPTool> builder)
    {
        builder.ToTable("MCPTools");
        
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
            
        builder.Property(t => t.Version)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);
            
        builder.Property(t => t.ServerUrl)
            .IsRequired()
            .HasMaxLength(500)
            .IsUnicode(false);
            
        builder.Property(t => t.ServerPort)
            .IsRequired()
            .HasDefaultValue(3000);
            
        builder.Property(t => t.AuthenticationType)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);
            
        builder.Property(t => t.AuthenticationConfig)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for auth configuration
            .IsUnicode(false);
            
        builder.Property(t => t.Capabilities)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for tool capabilities
            .IsUnicode(false);
            
        builder.Property(t => t.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(t => t.IsPublic)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(t => t.HealthStatus)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Unknown");
            
        builder.Property(t => t.LastHealthCheck)
            .IsRequired(false);
            
        builder.Property(t => t.UsageCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(t => t.AverageResponseTime)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 2);
            
        builder.Property(t => t.SuccessRate)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(5, 2);
            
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
        builder.HasOne(t => t.Tenant)
            .WithMany(tenant => tenant.MCPTools)
            .HasForeignKey(t => t.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(t => t.CreatedByUser)
            .WithMany()
            .HasForeignKey(t => t.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(t => t.UpdatedByUser)
            .WithMany()
            .HasForeignKey(t => t.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(t => new { t.Name, t.Version, t.TenantId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(t => new { t.TenantId, t.IsActive });
        builder.HasIndex(t => new { t.TenantId, t.IsPublic });
        builder.HasIndex(t => t.HealthStatus);
        builder.HasIndex(t => t.AuthenticationType);
        builder.HasIndex(t => t.UsageCount);
        builder.HasIndex(t => t.SuccessRate);
        builder.HasIndex(t => t.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(t => !t.IsDeleted);
    }
}
