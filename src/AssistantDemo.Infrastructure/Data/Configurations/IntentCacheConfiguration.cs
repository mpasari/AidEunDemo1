using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class IntentCacheConfiguration : IEntityTypeConfiguration<IntentCache>
{
    public void Configure(EntityTypeBuilder<IntentCache> builder)
    {
        builder.ToTable("IntentCache");
        
        builder.HasKey(ic => ic.Id);
        
        builder.Property(ic => ic.Id)
            .ValueGeneratedNever();
        
        builder.Property(ic => ic.UserInput)
            .IsRequired()
            .HasMaxLength(2000)
            .IsUnicode();
            
        builder.Property(ic => ic.UserInputHash)
            .IsRequired()
            .HasMaxLength(64)
            .IsUnicode(false);
            
        builder.Property(ic => ic.IntentType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(ic => ic.Confidence)
            .IsRequired()
            .HasPrecision(5, 4);
            
        builder.Property(ic => ic.ExtractedSlots)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for extracted slots
            .IsUnicode(false);
            
        builder.Property(ic => ic.ProcessingTime)
            .IsRequired()
            .HasPrecision(10, 2);
            
        builder.Property(ic => ic.LLMProvider)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(ic => ic.LLMModel)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(ic => ic.TokensUsed)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(ic => ic.Cost)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 4);
            
        builder.Property(ic => ic.HitCount)
            .IsRequired()
            .HasDefaultValue(1);
            
        builder.Property(ic => ic.LastHitAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ic => ic.ExpiresAt)
            .IsRequired();
            
        builder.Property(ic => ic.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ic => ic.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ic => ic.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(ic => ic.Tenant)
            .WithMany(t => t.IntentCache)
            .HasForeignKey(ic => ic.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(ic => ic.User)
            .WithMany(u => u.IntentCache)
            .HasForeignKey(ic => ic.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes
        builder.HasIndex(ic => new { ic.UserInputHash, ic.TenantId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(ic => new { ic.TenantId, ic.IntentType });
        builder.HasIndex(ic => new { ic.TenantId, ic.LLMProvider });
        builder.HasIndex(ic => ic.Confidence);
        builder.HasIndex(ic => ic.ProcessingTime);
        builder.HasIndex(ic => ic.HitCount);
        builder.HasIndex(ic => ic.LastHitAt);
        builder.HasIndex(ic => ic.ExpiresAt);
        builder.HasIndex(ic => ic.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(ic => !ic.IsDeleted);
    }
}
