using System.ComponentModel.DataAnnotations;

namespace SASDProject.Shared.Dtos;

/// <summary>ข้อมูลที่ใช้สมัครสมาชิก</summary>
public class RegisterRequest
{
    [Required(ErrorMessage = "กรุณากรอกชื่อผู้ใช้")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "ชื่อผู้ใช้ต้องยาว 3-50 ตัวอักษร")]
    [RegularExpression("^[a-zA-Z0-9_.]+$", ErrorMessage = "ชื่อผู้ใช้ใช้ได้เฉพาะ a-z, 0-9, _ และ .")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณากรอกอีเมล")]
    [EmailAddress(ErrorMessage = "รูปแบบอีเมลไม่ถูกต้อง")]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณากรอกชื่อที่แสดง")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "ชื่อที่แสดงต้องยาว 2-100 ตัวอักษร")]
    public string DisplayName { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณากรอกรหัสผ่าน")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "รหัสผ่านต้องยาวอย่างน้อย 6 ตัวอักษร")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>ข้อมูลที่ใช้เข้าสู่ระบบ (ใช้ได้ทั้งชื่อผู้ใช้หรืออีเมล)</summary>
public class LoginRequest
{
    [Required(ErrorMessage = "กรุณากรอกชื่อผู้ใช้หรืออีเมล")]
    public string UsernameOrEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณากรอกรหัสผ่าน")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>ผลลัพธ์หลังสมัคร/เข้าสู่ระบบสำเร็จ ประกอบด้วย JWT Token และข้อมูลผู้ใช้</summary>
public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserDto User { get; set; } = new();
}

/// <summary>ข้อมูลผู้ใช้ที่เปิดเผยได้ (ไม่มีรหัสผ่าน)</summary>
public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
