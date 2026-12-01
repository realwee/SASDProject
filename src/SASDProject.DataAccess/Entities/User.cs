namespace SASDProject.DataAccess.Entities;

/// <summary>
/// ผู้ใช้งานระบบ (สมาชิกเว็บบอร์ด)
/// ความสัมพันธ์: User 1 ---- * Topic, User 1 ---- * Comment
/// </summary>
public class User : BaseEntity
{
    /// <summary>ชื่อผู้ใช้สำหรับเข้าสู่ระบบ (ห้ามซ้ำ)</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>อีเมล (ห้ามซ้ำ)</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// รหัสผ่านที่ผ่านการ Hash แล้ว (ห้ามเก็บรหัสผ่านจริงลงฐานข้อมูลเด็ดขาด)
    /// จะใช้ PasswordHasher ของ ASP.NET Core Identity ในชั้น Service
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>ชื่อที่แสดงบนกระทู้และความเห็น (ชื่อผู้ตั้งกระทู้)</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>บทบาทของผู้ใช้ (Member / Admin)</summary>
    public UserRole Role { get; set; } = UserRole.Member;

    // ---------- Navigation Properties ----------

    /// <summary>กระทู้ทั้งหมดที่ผู้ใช้คนนี้เป็นคนตั้ง</summary>
    public ICollection<Topic> Topics { get; set; } = new List<Topic>();

    /// <summary>ความเห็นทั้งหมดที่ผู้ใช้คนนี้เขียน</summary>
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
