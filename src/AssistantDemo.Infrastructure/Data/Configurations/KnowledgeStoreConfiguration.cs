using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class KnowledgeStoreConfiguration : IEntityTypeConfiguration<KnowledgeStore>
{
    public void Configure(EntityTypeBuilder<KnowledgeStore> builder)
    {
        builder.ToTable("KnowledgeStores");
        
        builder.HasKey(ks => ks.Id);
        
        builder.Property(ks => ks.Id)
            .ValueGeneratedNever();
        
        builder.Property(ks => ks.Name)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(ks => ks.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(ks => ks.Type)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Vector");
            
        builder.Property(ks => ks.Configuration)
            .IsRequired()
            .HasMaxLength(4000) // JSON string for store configuration
            .IsUnicode(false);
            
        builder.Property(ks => ks.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(ks => ks.IsPublic)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(ks => ks.DocumentCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(ks => ks.TotalSizeBytes)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(ks => ks.LastIndexedAt)
            .IsRequired(false);
            
        builder.Property(ks => ks.IndexingStatus)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("NotStarted");
            
        builder.Property(ks => ks.SearchCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(ks => ks.AverageSearchTime)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 2);
            
        builder.Property(ks => ks.Tags)
            .IsRequired(false)
            .HasMaxLength(500) // Comma-separated tags
            .IsUnicode();
            
        builder.Property(ks => ks.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ks => ks.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ks => ks.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(ks => ks.Tenant)
            .WithMany(t => t.KnowledgeStores)
            .HasForeignKey(ks => ks.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(ks => ks.CreatedByUser)
            .WithMany()
            .HasForeignKey(ks => ks.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(ks => ks.UpdatedByUser)
            .WithMany()
            .HasForeignKey(ks => ks.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(ks => new { ks.Name, ks.TenantId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(ks => new { ks.TenantId, ks.Type });
        builder.HasIndex(ks => new { ks.TenantId, ks.IsActive });
        builder.HasIndex(ks => new { ks.TenantId, ks.IsPublic });
        builder.HasIndex(ks => ks.IndexingStatus);
        builder.HasIndex(ks => ks.DocumentCount);
        builder.HasIndex(ks => ks.SearchCount);
        builder.HasIndex(ks => ks.AverageSearchTime);
        builder.HasIndex(ks => ks.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(ks => !ks.IsDeleted);
    }
}
