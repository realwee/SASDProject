using System.Security.Claims;

namespace SASDProject.Web.Infrastructure;

/// <summary>ตัวช่วยอ่านข้อมูลผู้ใช้ที่ล็อกอิน (จาก Cookie) ใช้ได้ทั้งใน Controller และ Razor View</summary>
public static class UserExtensions
{
    public const string AccessTokenClaim = "access_token";

    public static int? GetUserId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public static string? GetAccessToken(this ClaimsPrincipal user) =>
        user.FindFirstValue(AccessTokenClaim);

    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole("Admin");

    /// <summary>ผู้ใช้คนนี้แก้ไข/ลบข้อมูลของ authorId ได้หรือไม่ (เจ้าของหรือ Admin) ใช้ซ่อน/แสดงปุ่มบนหน้าเว็บ</summary>
    public static bool CanModify(this ClaimsPrincipal user, int authorId) =>
        user.Identity?.IsAuthenticated == true && (user.GetUserId() == authorId || user.IsAdmin());
}
