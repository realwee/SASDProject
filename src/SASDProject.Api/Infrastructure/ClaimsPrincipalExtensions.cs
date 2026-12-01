using System.Security.Claims;

namespace SASDProject.Api.Infrastructure;

/// <summary>ตัวช่วยอ่านข้อมูลผู้ใช้ที่ล็อกอินอยู่จาก JWT Claims</summary>
public static class ClaimsPrincipalExtensions
{
    public const string UserIdClaim = "sub";
    public const string NameClaim = "name";
    public const string RoleClaim = "role";

    public static int GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(UserIdClaim);
        return int.TryParse(value, out var id)
            ? id
            : throw new Exceptions.UnauthorizedException("กรุณาเข้าสู่ระบบ");
    }

    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole("Admin");
}
