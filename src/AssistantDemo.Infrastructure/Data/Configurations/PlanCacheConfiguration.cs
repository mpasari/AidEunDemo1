using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class PlanCacheConfiguration : IEntityTypeConfiguration<PlanCache>
{
    public void Configure(EntityTypeBuilder<PlanCache> builder)
    {
        builder.ToTable("PlanCache");
        
        builder.HasKey(pc => pc.Id);
        
        builder.Property(pc => pc.Id)
            .ValueGeneratedNever();
        
        builder.Property(pc => pc.IntentHash)
            .IsRequired()
            .HasMaxLength(64)
            .IsUnicode(false);
            
        builder.Property(pc => pc.IntentType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(pc => pc.PlanDefinition)
            .IsRequired()
            .HasMaxLength(8000) // JSON string for plan definition
            .IsUnicode(false);
            
        builder.Property(pc => pc.PlanHash)
            .IsRequired()
            .HasMaxLength(64)
            .IsUnicode(false);
            
        builder.Property(pc => pc.ExecutionStrategy)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false)
            .HasDefaultValue("Sequential");
            
        builder.Property(pc => pc.EstimatedSteps)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(pc => pc.EstimatedExecutionTime)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 2);
            
        builder.Property(pc => pc.EstimatedCost)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 4);
            
        builder.Property(pc => pc.ProcessingTime)
            .IsRequired()
            .HasPrecision(10, 2);
            
        builder.Property(pc => pc.LLMProvider)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(pc => pc.LLMModel)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(pc => pc.TokensUsed)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(pc => pc.Cost)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 4);
            
        builder.Property(pc => pc.HitCount)
            .IsRequired()
            .HasDefaultValue(1);
            
        builder.Property(pc => pc.LastHitAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(pc => pc.ExpiresAt)
            .IsRequired();
            
        builder.Property(pc => pc.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(pc => pc.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(pc => pc.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(pc => pc.Tenant)
            .WithMany(t => t.PlanCache)
            .HasForeignKey(pc => pc.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(pc => pc.User)
            .WithMany(u => u.PlanCache)
            .HasForeignKey(pc => pc.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes
        builder.HasIndex(pc => new { pc.IntentHash, pc.TenantId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(pc => new { pc.TenantId, pc.IntentType });
        builder.HasIndex(pc => new { pc.TenantId, pc.ExecutionStrategy });
        builder.HasIndex(pc => new { pc.TenantId, pc.LLMProvider });
        builder.HasIndex(pc => pc.EstimatedSteps);
        builder.HasIndex(pc => pc.EstimatedExecutionTime);
        builder.HasIndex(pc => pc.EstimatedCost);
        builder.HasIndex(pc => pc.ProcessingTime);
        builder.HasIndex(pc => pc.HitCount);
        builder.HasIndex(pc => pc.LastHitAt);
        builder.HasIndex(pc => pc.ExpiresAt);
        builder.HasIndex(pc => pc.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(pc => !pc.IsDeleted);
    }
}
