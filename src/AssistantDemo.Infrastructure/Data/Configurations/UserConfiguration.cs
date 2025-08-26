using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        
        builder.HasKey(u => u.Id);
        
        builder.Property(u => u.Id)
            .ValueGeneratedNever(); // We'll generate GUIDs in application code
        
        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255)
            .IsUnicode(false);
            
        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode();
            
        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode();
            
        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255)
            .IsUnicode(false);
            
        builder.Property(u => u.PasswordSalt)
            .IsRequired()
            .HasMaxLength(255)
            .IsUnicode(false);
            
        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(u => u.LastLoginAt)
            .IsRequired(false);
            
        builder.Property(u => u.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(u => u.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(u => u.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(u => u.Tenant)
            .WithMany(t => t.Users)
            .HasForeignKey(u => u.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(u => u.CreatedByUser)
            .WithMany()
            .HasForeignKey(u => u.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(u => u.UpdatedByUser)
            .WithMany()
            .HasForeignKey(u => u.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(u => u.Username)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            
        builder.HasIndex(u => new { u.TenantId, u.IsActive });
        builder.HasIndex(u => u.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(u => !u.IsDeleted);
    }
}
