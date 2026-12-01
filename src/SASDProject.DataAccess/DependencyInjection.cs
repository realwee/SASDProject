using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace SASDProject.DataAccess;

/// <summary>
/// Extension method สำหรับลงทะเบียน Data Access Layer เข้า Dependency Injection
/// ชั้น API เรียกแค่ builder.Services.AddDataAccess(connectionString) บรรทัดเดียว
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                    {
                        // ให้ไฟล์ Migration อยู่ในโปรเจกต์ DataAccess (ไม่ใช่โปรเจกต์ API)
                        npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                        // ลองเชื่อมต่อใหม่อัตโนมัติ เผื่อ Cloud DB (เช่น Neon) กำลังตื่นจากโหมด sleep
                        npgsql.EnableRetryOnFailure(maxRetryCount: 5);
                    })
                   // ตั้งชื่อตาราง/คอลัมน์แบบ snake_case ตามธรรมเนียม PostgreSQL เช่น parent_comment_id
                   .UseSnakeCaseNamingConvention());

        return services;
    }
}
