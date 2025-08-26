using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class WorkflowConfiguration : IEntityTypeConfiguration<Workflow>
{
    public void Configure(EntityTypeBuilder<Workflow> builder)
    {
        builder.ToTable("Workflows");
        
        builder.HasKey(w => w.Id);
        
        builder.Property(w => w.Id)
            .ValueGeneratedNever();
        
        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(w => w.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(w => w.Version)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);
            
        builder.Property(w => w.WorkflowType)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Sequential");
            
        builder.Property(w => w.Definition)
            .IsRequired()
            .HasMaxLength(8000) // JSON string for workflow definition
            .IsUnicode(false);
            
        builder.Property(w => w.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(w => w.IsPublished)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(w => w.PublishedAt)
            .IsRequired(false);
            
        builder.Property(w => w.PublishedBy)
            .IsRequired(false);
            
        builder.Property(w => w.ExecutionCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(w => w.SuccessRate)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(5, 2);
            
        builder.Property(w => w.AverageExecutionTime)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 2);
            
        builder.Property(w => w.Tags)
            .IsRequired(false)
            .HasMaxLength(500) // Comma-separated tags
            .IsUnicode();
            
        builder.Property(w => w.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(w => w.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(w => w.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(w => w.Tenant)
            .WithMany(t => t.Workflows)
            .HasForeignKey(w => w.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(w => w.CreatedByUser)
            .WithMany()
            .HasForeignKey(w => w.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(w => w.UpdatedByUser)
            .WithMany()
            .HasForeignKey(w => w.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(w => w.PublishedByUser)
            .WithMany()
            .HasForeignKey(w => w.PublishedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(w => new { w.Name, w.Version, w.TenantId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(w => new { w.TenantId, w.WorkflowType });
        builder.HasIndex(w => new { w.TenantId, w.IsActive });
        builder.HasIndex(w => new { w.TenantId, w.IsPublished });
        builder.HasIndex(w => w.ExecutionCount);
        builder.HasIndex(w => w.SuccessRate);
        builder.HasIndex(w => w.AverageExecutionTime);
        builder.HasIndex(w => w.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(w => !w.IsDeleted);
    }
}
