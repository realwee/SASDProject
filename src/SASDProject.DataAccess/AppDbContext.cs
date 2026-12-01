using Microsoft.EntityFrameworkCore;
using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess;

/// <summary>
/// DbContext หลักของระบบ ทำหน้าที่เป็นตัวกลางระหว่างโค้ด C# กับฐานข้อมูล PostgreSQL
/// แต่ละ DbSet แทนหนึ่งตารางในฐานข้อมูล
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<TopicTag> TopicTags => Set<TopicTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // โหลด Configuration ทุกคลาสที่ implement IEntityTypeConfiguration<T>
        // ในโปรเจกต์นี้อัตโนมัติ (UserConfiguration, TopicConfiguration, ...)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    /// <summary>
    /// Override SaveChanges เพื่อเติมวันเวลาสร้าง/แก้ไขให้อัตโนมัติก่อนบันทึก
    /// </summary>
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyAuditTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>
    /// ตั้งค่า CreatedAt / UpdatedAt / TaggedAt ด้วยเวลา UTC
    /// (Npgsql บังคับให้ DateTime ที่ลงคอลัมน์ timestamptz ต้องเป็น DateTimeKind.Utc)
    /// </summary>
    private void ApplyAuditTimestamps()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                // ถ้า Seed Data กำหนด CreatedAt มาเองแล้ว ให้ใช้ค่านั้น (เพื่อจำลองกระทู้เก่า)
                if (entry.Entity.CreatedAt == default)
                {
                    entry.Entity.CreatedAt = now;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                // ป้องกันไม่ให้ CreatedAt ถูกเขียนทับตอนแก้ไข
                entry.Property(e => e.CreatedAt).IsModified = false;
            }
        }

        foreach (var entry in ChangeTracker.Entries<TopicTag>())
        {
            if (entry.State == EntityState.Added && entry.Entity.TaggedAt == default)
            {
                entry.Entity.TaggedAt = now;
            }
        }
    }
}
