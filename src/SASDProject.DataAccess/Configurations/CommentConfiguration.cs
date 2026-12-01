using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess.Configurations;

/// <summary>
/// กำหนดโครงสร้างตาราง comments
/// จุดสำคัญคือความสัมพันธ์แบบ Self-Referencing (Comment -> Comment) สำหรับ Nested Comment
/// </summary>
public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("comments");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Content).IsRequired().HasMaxLength(5000);

        // One-to-Many: Topic 1 ---- * Comment
        // Cascade = ลบกระทู้แล้วความเห็นทั้งหมดในกระทู้ถูกลบตามไปด้วย
        builder.HasOne(c => c.Topic)
               .WithMany(t => t.Comments)
               .HasForeignKey(c => c.TopicId)
               .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many: User 1 ---- * Comment
        builder.HasOne(c => c.Author)
               .WithMany(u => u.Comments)
               .HasForeignKey(c => c.AuthorId)
               .OnDelete(DeleteBehavior.Restrict);

        // Self-Referencing: Comment 1 ---- * Comment (Nested Comment)
        // ParentCommentId เป็น nullable: null = ความเห็นหลัก
        // Cascade = ลบความเห็นแม่แล้วความเห็นย่อยทั้งหมดใต้มันถูกลบตาม
        // (PostgreSQL รองรับ cascade หลายเส้นทาง ต่างจาก SQL Server ที่จะ error)
        builder.HasOne(c => c.ParentComment)
               .WithMany(c => c.Replies)
               .HasForeignKey(c => c.ParentCommentId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Cascade);

        // Index สำหรับดึงความเห็นทั้งหมดของกระทู้ เรียงตามเวลา
        builder.HasIndex(c => new { c.TopicId, c.CreatedAt });
        builder.HasIndex(c => c.ParentCommentId);
        builder.HasIndex(c => c.AuthorId);
    }
}
