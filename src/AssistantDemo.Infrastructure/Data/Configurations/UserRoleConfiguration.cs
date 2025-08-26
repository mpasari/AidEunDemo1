using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles");
        
        builder.HasKey(ur => new { ur.UserId, ur.RoleId });
        
        builder.Property(ur => ur.AssignedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ur => ur.AssignedBy)
            .IsRequired();
            
        builder.Property(ur => ur.ExpiresAt)
            .IsRequired(false);
            
        builder.Property(ur => ur.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(ur => ur.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ur => ur.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ur => ur.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(ur => ur.AssignedByUser)
            .WithMany()
            .HasForeignKey(ur => ur.AssignedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(ur => ur.CreatedByUser)
            .WithMany()
            .HasForeignKey(ur => ur.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(ur => ur.UpdatedByUser)
            .WithMany()
            .HasForeignKey(ur => ur.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(ur => new { ur.UserId, ur.IsActive });
        builder.HasIndex(ur => new { ur.RoleId, ur.IsActive });
        builder.HasIndex(ur => ur.AssignedAt);
        builder.HasIndex(ur => ur.ExpiresAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(ur => !ur.IsDeleted);
    }
}
