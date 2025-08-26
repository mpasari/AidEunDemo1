using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class ToolPermissionConfiguration : IEntityTypeConfiguration<ToolPermission>
{
    public void Configure(EntityTypeBuilder<ToolPermission> builder)
    {
        builder.ToTable("ToolPermissions");
        
        builder.HasKey(tp => tp.Id);
        
        builder.Property(tp => tp.Id)
            .ValueGeneratedNever();
        
        builder.Property(tp => tp.PermissionType)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(tp => tp.PermissionLevel)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Read");
            
        builder.Property(tp => tp.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(tp => tp.GrantedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(tp => tp.ExpiresAt)
            .IsRequired(false);
            
        builder.Property(tp => tp.Reason)
            .IsRequired(false)
            .HasMaxLength(500)
            .IsUnicode();
            
        builder.Property(tp => tp.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for permission metadata
            .IsUnicode(false);
            
        builder.Property(tp => tp.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(tp => tp.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(tp => tp.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(tp => tp.Tool)
            .WithMany(t => t.Permissions)
            .HasForeignKey(tp => tp.ToolId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(tp => tp.ToolFunction)
            .WithMany()
            .HasForeignKey(tp => tp.ToolFunctionId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(tp => tp.Role)
            .WithMany()
            .HasForeignKey(tp => tp.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(tp => tp.User)
            .WithMany()
            .HasForeignKey(tp => tp.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(tp => tp.GrantedByUser)
            .WithMany()
            .HasForeignKey(tp => tp.GrantedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(tp => tp.CreatedByUser)
            .WithMany()
            .HasForeignKey(tp => tp.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(tp => tp.UpdatedByUser)
            .WithMany()
            .HasForeignKey(tp => tp.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(tp => new { tp.ToolId, tp.RoleId, tp.ToolFunctionId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0 AND [RoleId] IS NOT NULL");
            
        builder.HasIndex(tp => new { tp.ToolId, tp.UserId, tp.ToolFunctionId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0 AND [UserId] IS NOT NULL");
            
        builder.HasIndex(tp => new { tp.ToolId, tp.IsActive });
        builder.HasIndex(tp => new { tp.RoleId, tp.IsActive });
        builder.HasIndex(tp => new { tp.UserId, tp.IsActive });
        builder.HasIndex(tp => tp.PermissionType);
        builder.HasIndex(tp => tp.PermissionLevel);
        builder.HasIndex(tp => tp.GrantedAt);
        builder.HasIndex(tp => tp.ExpiresAt);
        builder.HasIndex(tp => tp.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(tp => !tp.IsDeleted);
    }
}
