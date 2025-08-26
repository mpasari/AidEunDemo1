using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class DocumentCollectionConfiguration : IEntityTypeConfiguration<DocumentCollection>
{
    public void Configure(EntityTypeBuilder<DocumentCollection> builder)
    {
        builder.ToTable("DocumentCollections");
        
        builder.HasKey(dc => dc.Id);
        
        builder.Property(dc => dc.Id)
            .ValueGeneratedNever();
        
        builder.Property(dc => dc.Name)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode();
            
        builder.Property(dc => dc.Description)
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode();
            
        builder.Property(dc => dc.Type)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false)
            .HasDefaultValue("General");
            
        builder.Property(dc => dc.Tags)
            .IsRequired(false)
            .HasMaxLength(500) // Comma-separated tags
            .IsUnicode();
            
        builder.Property(dc => dc.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(dc => dc.IsPublic)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(dc => dc.DocumentCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(dc => dc.TotalSizeBytes)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(dc => dc.LastUpdatedAt)
            .IsRequired(false);
            
        builder.Property(dc => dc.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for collection metadata
            .IsUnicode(false);
            
        builder.Property(dc => dc.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(dc => dc.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(dc => dc.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(dc => dc.Tenant)
            .WithMany(t => t.DocumentCollections)
            .HasForeignKey(dc => dc.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(dc => dc.KnowledgeStore)
            .WithMany(ks => ks.Collections)
            .HasForeignKey(dc => dc.KnowledgeStoreId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(dc => dc.CreatedByUser)
            .WithMany()
            .HasForeignKey(dc => dc.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(dc => dc.UpdatedByUser)
            .WithMany()
            .HasForeignKey(dc => dc.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(dc => new { dc.Name, dc.TenantId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(dc => new { dc.TenantId, dc.Type });
        builder.HasIndex(dc => new { dc.TenantId, dc.IsActive });
        builder.HasIndex(dc => new { dc.TenantId, dc.IsPublic });
        builder.HasIndex(dc => new { dc.KnowledgeStoreId, dc.IsActive });
        builder.HasIndex(dc => dc.DocumentCount);
        builder.HasIndex(dc => dc.TotalSizeBytes);
        builder.HasIndex(dc => dc.LastUpdatedAt);
        builder.HasIndex(dc => dc.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(dc => !dc.IsDeleted);
    }
}
