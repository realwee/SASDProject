using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SASDProject.DataAccess;

/// <summary>
/// Factory สำหรับเครื่องมือ "dotnet ef" ตอน Design-time (สร้าง Migration / สร้าง SQL Script)
/// ทำให้สั่ง Migration ได้โดยไม่ต้องรันโปรเจกต์ API
/// ลำดับการหา Connection String:
///   1) Environment Variable ชื่อ ConnectionStrings__DefaultConnection (ใช้ตอนต่อ Neon.tech)
///   2) ค่าเริ่มต้นสำหรับ PostgreSQL ที่ติดตั้งในเครื่อง (localhost)
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=sasd_webboard;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new AppDbContext(options);
    }
}
