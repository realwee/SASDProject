using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess.Configurations;

/// <summary>
/// กำหนดตารางกลาง topic_tags สำหรับความสัมพันธ์ Many-to-Many ระหว่าง Topic กับ Tag
/// </summary>
public class TopicTagConfiguration : IEntityTypeConfiguration<TopicTag>
{
    public void Configure(EntityTypeBuilder<TopicTag> builder)
    {
        builder.ToTable("topic_tags");

        // Composite Primary Key: กระทู้หนึ่งติดแท็กเดิมซ้ำไม่ได้
        builder.HasKey(tt => new { tt.TopicId, tt.TagId });

        // ลบกระทู้ -> ลบการติดแท็กของกระทู้นั้นด้วย (แต่ตัว Tag ยังอยู่)
        builder.HasOne(tt => tt.Topic)
               .WithMany(t => t.TopicTags)
               .HasForeignKey(tt => tt.TopicId)
               .OnDelete(DeleteBehavior.Cascade);

        // ลบแท็ก -> ลบการติดแท็กนั้นออกจากทุกกระทู้ (แต่กระทู้ยังอยู่)
        builder.HasOne(tt => tt.Tag)
               .WithMany(t => t.TopicTags)
               .HasForeignKey(tt => tt.TagId)
               .OnDelete(DeleteBehavior.Cascade);

        // Index สำหรับการกรองกระทู้ตามแท็ก (WHERE tag_id = ?)
        builder.HasIndex(tt => tt.TagId);
    }
}
