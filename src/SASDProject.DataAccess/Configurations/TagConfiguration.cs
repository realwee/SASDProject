using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess.Configurations;

/// <summary>กำหนดโครงสร้างตาราง tags</summary>
public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("tags");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name).IsRequired().HasMaxLength(50);

        // ชื่อแท็กห้ามซ้ำ (ชั้น Service จะ Trim และตัด # ออกก่อนบันทึก)
        builder.HasIndex(t => t.Name).IsUnique();
    }
}
