using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess.Configurations;

/// <summary>กำหนดโครงสร้างตาราง topics และความสัมพันธ์กับ Room / User</summary>
public class TopicConfiguration : IEntityTypeConfiguration<Topic>
{
    public void Configure(EntityTypeBuilder<Topic> builder)
    {
        builder.ToTable("topics");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Content).IsRequired(); // PostgreSQL: text (ไม่จำกัดความยาว)
        builder.Property(t => t.ViewCount).HasDefaultValue(0);
        builder.Property(t => t.IsPinned).HasDefaultValue(false);

        // One-to-Many: Room 1 ---- * Topic
        // Restrict = ห้ามลบห้องที่ยังมีกระทู้อยู่ ป้องกันข้อมูลหายโดยไม่ตั้งใจ
        builder.HasOne(t => t.Room)
               .WithMany(r => r.Topics)
               .HasForeignKey(t => t.RoomId)
               .OnDelete(DeleteBehavior.Restrict);

        // One-to-Many: User 1 ---- * Topic
        // Restrict = ห้ามลบผู้ใช้ที่ยังมีกระทู้อยู่
        builder.HasOne(t => t.Author)
               .WithMany(u => u.Topics)
               .HasForeignKey(t => t.AuthorId)
               .OnDelete(DeleteBehavior.Restrict);

        // Index สำหรับหน้า "กระทู้ในห้อง" ที่เรียงจากใหม่ไปเก่า
        builder.HasIndex(t => new { t.RoomId, t.CreatedAt });
        builder.HasIndex(t => t.AuthorId);
    }
}
