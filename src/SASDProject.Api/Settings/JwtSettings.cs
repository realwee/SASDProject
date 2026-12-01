namespace SASDProject.Api.Settings;

/// <summary>ค่าตั้งค่า JWT อ่านจาก appsettings.json ส่วน "Jwt"</summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "SASDProject.Api";
    public string Audience { get; set; } = "SASDProject.Web";

    /// <summary>
    /// Secret Key สำหรับเซ็น Token (ต้องยาวอย่างน้อย 32 ตัวอักษร)
    /// บน Cloud ให้ตั้งผ่าน Environment Variable ชื่อ Jwt__Key ห้าม Commit ค่าจริงขึ้น GitHub
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>อายุของ Token (นาที)</summary>
    public int ExpiresInMinutes { get; set; } = 60 * 24 * 7;
}
