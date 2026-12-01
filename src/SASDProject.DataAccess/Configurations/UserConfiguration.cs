using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess.Configurations;

/// <summary>
/// กำหนดโครงสร้างตาราง users ด้วย Fluent API
/// (แยกไฟล์ Configuration ต่อ Entity เพื่อให้ AppDbContext สั้นและอ่านง่าย)
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Username).IsRequired().HasMaxLength(50);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
        builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);
        builder.Property(u => u.DisplayName).IsRequired().HasMaxLength(100);

        // เก็บ enum เป็นข้อความ เช่น "Member", "Admin" แทนตัวเลข
        builder.Property(u => u.Role)
               .HasConversion<string>()
               .HasMaxLength(20)
               .IsRequired();

        // Username และ Email ห้ามซ้ำกันในระบบ
        builder.HasIndex(u => u.Username).IsUnique();
        builder.HasIndex(u => u.Email).IsUnique();
    }
}
