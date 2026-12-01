using Npgsql;

namespace SASDProject.Api.Infrastructure;

/// <summary>
/// หา Connection String ของ PostgreSQL จากหลายแหล่ง เพื่อให้รันได้ทั้ง Local และ Cloud โดยไม่ต้องแก้โค้ด
/// ลำดับความสำคัญ:
///   1) ConnectionStrings:DefaultConnection (appsettings.json หรือ Environment Variable ConnectionStrings__DefaultConnection)
///   2) Environment Variable DATABASE_URL (รูปแบบ URL ที่ Neon / Render / Supabase ให้มา)
/// รองรับทั้งรูปแบบ "Host=...;Database=..." และ "postgresql://user:pass@host/db?sslmode=require"
/// </summary>
public static class ConnectionStringHelper
{
    public static string Resolve(IConfiguration configuration)
    {
        var raw = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(raw))
        {
            raw = configuration["DATABASE_URL"];
        }

        if (string.IsNullOrWhiteSpace(raw))
        {
            throw new InvalidOperationException(
                "ไม่พบ Connection String กรุณาตั้งค่า ConnectionStrings:DefaultConnection ใน appsettings.json " +
                "หรือ Environment Variable ConnectionStrings__DefaultConnection / DATABASE_URL");
        }

        return raw.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
               raw.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)
            ? FromUrl(raw)
            : raw;
    }

    /// <summary>แปลง URL แบบ postgresql://user:pass@host:port/db?sslmode=require เป็นรูปแบบที่ Npgsql ใช้</summary>
    private static string FromUrl(string url)
    {
        var uri = new Uri(url);
        var userInfo = uri.UserInfo.Split(':', 2);

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
            // Cloud Database (Neon/Supabase) บังคับใช้ SSL
            SslMode = SslMode.Require
        };

        // อ่าน sslmode จาก Query String ถ้ามี (เช่น sslmode=disable สำหรับ Local)
        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
        if (Enum.TryParse<SslMode>(query["sslmode"], ignoreCase: true, out var sslMode))
        {
            builder.SslMode = sslMode;
        }

        return builder.ConnectionString;
    }
}
