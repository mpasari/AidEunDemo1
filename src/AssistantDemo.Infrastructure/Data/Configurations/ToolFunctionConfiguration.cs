using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class ToolFunctionConfiguration : IEntityTypeConfiguration<ToolFunction>
{
    public void Configure(EntityTypeBuilder<ToolFunction> builder)
    {
        builder.ToTable("ToolFunctions");
        
        builder.HasKey(tf => tf.Id);
        
        builder.Property(tf => tf.Id)
            .ValueGeneratedNever();
        
        builder.Property(tf => tf.Name)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(false);
            
        builder.Property(tf => tf.DisplayName)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(tf => tf.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(tf => tf.Parameters)
            .IsRequired()
            .HasMaxLength(4000) // JSON string for function parameters
            .IsUnicode(false);
            
        builder.Property(tf => tf.ReturnType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(tf => tf.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(tf => tf.IsPublic)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(tf => tf.UsageCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(tf => tf.SuccessRate)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(5, 2);
            
        builder.Property(tf => tf.AverageResponseTime)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 2);
            
        builder.Property(tf => tf.Tags)
            .IsRequired(false)
            .HasMaxLength(500) // Comma-separated tags
            .IsUnicode();
            
        builder.Property(tf => tf.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(tf => tf.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(tf => tf.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(tf => tf.Tool)
            .WithMany(t => t.Functions)
            .HasForeignKey(tf => tf.ToolId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(tf => tf.CreatedByUser)
            .WithMany()
            .HasForeignKey(tf => tf.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(tf => tf.UpdatedByUser)
            .WithMany()
            .HasForeignKey(tf => tf.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(tf => new { tf.ToolId, tf.Name })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(tf => new { tf.ToolId, tf.IsActive });
        builder.HasIndex(tf => new { tf.ToolId, tf.IsPublic });
        builder.HasIndex(tf => tf.ReturnType);
        builder.HasIndex(tf => tf.UsageCount);
        builder.HasIndex(tf => tf.SuccessRate);
        builder.HasIndex(tf => tf.AverageResponseTime);
        builder.HasIndex(tf => tf.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(tf => !tf.IsDeleted);
    }
}
