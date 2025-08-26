using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class ResponseCacheConfiguration : IEntityTypeConfiguration<ResponseCache>
{
    public void Configure(EntityTypeBuilder<ResponseCache> builder)
    {
        builder.ToTable("ResponseCache");
        
        builder.HasKey(rc => rc.Id);
        
        builder.Property(rc => rc.Id)
            .ValueGeneratedNever();
        
        builder.Property(rc => rc.QueryHash)
            .IsRequired()
            .HasMaxLength(64)
            .IsUnicode(false);
            
        builder.Property(rc => rc.ResponseContent)
            .IsRequired()
            .HasMaxLength(8000) // Large text for response content
            .IsUnicode();
            
        builder.Property(rc => rc.ResponseType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(rc => rc.Confidence)
            .IsRequired()
            .HasPrecision(5, 4);
            
        builder.Property(rc => rc.ProcessingTime)
            .IsRequired()
            .HasPrecision(10, 2);
            
        builder.Property(rc => rc.LLMProvider)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(rc => rc.LLMModel)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(rc => rc.TokensUsed)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(rc => rc.Cost)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 4);
            
        builder.Property(rc => rc.HitCount)
            .IsRequired()
            .HasDefaultValue(1);
            
        builder.Property(rc => rc.LastHitAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(rc => rc.ExpiresAt)
            .IsRequired();
            
        builder.Property(rc => rc.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for response metadata
            .IsUnicode(false);
            
        builder.Property(rc => rc.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(rc => rc.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(rc => rc.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(rc => rc.Tenant)
            .WithMany(t => t.ResponseCache)
            .HasForeignKey(rc => rc.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(rc => rc.User)
            .WithMany(u => u.ResponseCache)
            .HasForeignKey(rc => rc.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes
        builder.HasIndex(rc => new { rc.QueryHash, rc.TenantId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(rc => new { rc.TenantId, rc.ResponseType });
        builder.HasIndex(rc => new { rc.TenantId, rc.LLMProvider });
        builder.HasIndex(rc => rc.Confidence);
        builder.HasIndex(rc => rc.ProcessingTime);
        builder.HasIndex(rc => rc.HitCount);
        builder.HasIndex(rc => rc.LastHitAt);
        builder.HasIndex(rc => rc.ExpiresAt);
        builder.HasIndex(rc => rc.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(rc => !rc.IsDeleted);
    }
}
