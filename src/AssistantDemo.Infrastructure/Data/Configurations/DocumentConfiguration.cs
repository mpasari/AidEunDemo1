using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents");
        
        builder.HasKey(d => d.Id);
        
        builder.Property(d => d.Id)
            .ValueGeneratedNever();
        
        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(500)
            .IsUnicode();
            
        builder.Property(d => d.FileName)
            .IsRequired()
            .HasMaxLength(500)
            .IsUnicode();
            
        builder.Property(d => d.FilePath)
            .IsRequired()
            .HasMaxLength(1000)
            .IsUnicode(false);
            
        builder.Property(d => d.FileType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(d => d.FileSize)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(d => d.ContentHash)
            .IsRequired()
            .HasMaxLength(64)
            .IsUnicode(false);
            
        builder.Property(d => d.Content)
            .IsRequired(false)
            .HasMaxLength(8000) // Large text for document content
            .IsUnicode();
            
        builder.Property(d => d.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for document metadata
            .IsUnicode(false);
            
        builder.Property(d => d.Status)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Uploaded");
            
        builder.Property(d => d.ProcessingStatus)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Pending");
            
        builder.Property(d => d.ProcessingStartedAt)
            .IsRequired(false);
            
        builder.Property(d => d.ProcessingCompletedAt)
            .IsRequired(false);
            
        builder.Property(d => d.ProcessingError)
            .IsRequired(false)
            .HasMaxLength(2000)
            .IsUnicode();
            
        builder.Property(d => d.IsIndexed)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(d => d.IndexedAt)
            .IsRequired(false);
            
        builder.Property(d => d.VectorCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(d => d.AccessCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(d => d.LastAccessedAt)
            .IsRequired(false);
            
        builder.Property(d => d.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(d => d.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(d => d.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(d => d.Tenant)
            .WithMany(t => t.Documents)
            .HasForeignKey(d => d.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(d => d.KnowledgeStore)
            .WithMany(ks => ks.Documents)
            .HasForeignKey(d => d.KnowledgeStoreId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(d => d.Collection)
            .WithMany(c => c.Documents)
            .HasForeignKey(d => d.CollectionId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(d => d.UploadedByUser)
            .WithMany(u => u.Documents)
            .HasForeignKey(d => d.UploadedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(d => d.CreatedByUser)
            .WithMany()
            .HasForeignKey(d => d.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(d => d.UpdatedByUser)
            .WithMany()
            .HasForeignKey(d => d.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(d => new { d.Name, d.TenantId });
        builder.HasIndex(d => new { d.FileName, d.TenantId });
        builder.HasIndex(d => new { d.ContentHash, d.TenantId });
        builder.HasIndex(d => new { d.TenantId, d.FileType });
        builder.HasIndex(d => new { d.TenantId, d.Status });
        builder.HasIndex(d => new { d.TenantId, d.ProcessingStatus });
        builder.HasIndex(d => new { d.TenantId, d.IsIndexed });
        builder.HasIndex(d => new { d.KnowledgeStoreId, d.Status });
        builder.HasIndex(d => new { d.CollectionId, d.Status });
        builder.HasIndex(d => d.FileSize);
        builder.HasIndex(d => d.VectorCount);
        builder.HasIndex(d => d.AccessCount);
        builder.HasIndex(d => d.LastAccessedAt);
        builder.HasIndex(d => d.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(d => !d.IsDeleted);
    }
}
