using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AssistantDemo.Core.Entities;

namespace AssistantDemo.Infrastructure.Data.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("Messages");
        
        builder.HasKey(m => m.Id);
        
        builder.Property(m => m.Id)
            .ValueGeneratedNever();
        
        builder.Property(m => m.Content)
            .IsRequired()
            .HasMaxLength(8000) // Large text for message content
            .IsUnicode();
            
        builder.Property(m => m.Role)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("User");
            
        builder.Property(m => m.MessageType)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Text");
            
        builder.Property(m => m.Status)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasDefaultValue("Sent");
            
        builder.Property(m => m.Tokens)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(m => m.Cost)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 4);
            
        builder.Property(m => m.ProcessingTime)
            .IsRequired()
            .HasDefaultValue(0.0)
            .HasPrecision(10, 2);
            
        builder.Property(m => m.Metadata)
            .IsRequired(false)
            .HasMaxLength(4000) // JSON string for message metadata
            .IsUnicode(false);
            
        builder.Property(m => m.ParentMessageId)
            .IsRequired(false);
            
        builder.Property(m => m.ThreadId)
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(false);
            
        builder.Property(m => m.SequenceNumber)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(m => m.IsEdited)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(m => m.EditedAt)
            .IsRequired(false);
            
        builder.Property(m => m.EditedBy)
            .IsRequired(false);
            
        builder.Property(m => m.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(m => m.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(m => m.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(m => m.Conversation)
            .WithMany(c => c.Messages)
            .HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(m => m.User)
            .WithMany(u => u.Messages)
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(m => m.ParentMessage)
            .WithMany()
            .HasForeignKey(m => m.ParentMessageId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(m => m.CreatedByUser)
            .WithMany()
            .HasForeignKey(m => m.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(m => m.UpdatedByUser)
            .WithMany()
            .HasForeignKey(m => m.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(m => m.EditedByUser)
            .WithMany()
            .HasForeignKey(m => m.EditedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(m => new { m.ConversationId, m.SequenceNumber });
        builder.HasIndex(m => new { m.ConversationId, m.CreatedAt });
        builder.HasIndex(m => new { m.UserId, m.CreatedAt });
        builder.HasIndex(m => m.Role);
        builder.HasIndex(m => m.MessageType);
        builder.HasIndex(m => m.Status);
        builder.HasIndex(m => m.ThreadId);
        builder.HasIndex(m => m.ParentMessageId);
        builder.HasIndex(m => m.CreatedAt);
        
        // Query filter for soft delete
        builder.HasQueryFilter(m => !m.IsDeleted);
    }
}
