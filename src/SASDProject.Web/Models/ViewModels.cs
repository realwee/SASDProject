using System.ComponentModel.DataAnnotations;
using SASDProject.Shared.Dtos;

namespace SASDProject.Web.Models;

/// <summary>ข้อมูลสำหรับหน้ารายการกระทู้ (หน้าแรก / กรองตามห้อง / กรองตามแท็ก / ค้นหา)</summary>
public class TopicListViewModel
{
    public PagedResult<TopicSummaryDto> Topics { get; set; } = new();
    public RoomDto? Room { get; set; }
    public string? Tag { get; set; }
    public string? Search { get; set; }
}

/// <summary>ข้อมูลสำหรับหน้าอ่านกระทู้</summary>
public class TopicDetailsViewModel
{
    public TopicDetailDto Topic { get; set; } = new();
}

/// <summary>ฟอร์มตั้งกระทู้ / แก้ไขกระทู้</summary>
public class TopicFormViewModel
{
    public int? Id { get; set; }

    [Display(Name = "หัวข้อกระทู้")]
    [Required(ErrorMessage = "กรุณากรอกหัวข้อกระทู้")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "หัวข้อต้องยาว 5-200 ตัวอักษร")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "เนื้อหา")]
    [Required(ErrorMessage = "กรุณากรอกเนื้อหากระทู้")]
    [StringLength(20000, MinimumLength = 10, ErrorMessage = "เนื้อหาต้องยาวอย่างน้อย 10 ตัวอักษร")]
    public string Content { get; set; } = string.Empty;

    [Display(Name = "ห้อง")]
    [Range(1, int.MaxValue, ErrorMessage = "กรุณาเลือกห้อง")]
    public int RoomId { get; set; }

    /// <summary>แท็กที่ผู้ใช้พิมพ์ คั่นด้วยเครื่องหมายจุลภาคหรือเว้นวรรค เช่น "#คำถาม, #dotnet"</summary>
    [Display(Name = "แท็ก")]
    [StringLength(300)]
    public string? TagsText { get; set; }

    /// <summary>รายชื่อห้องสำหรับ Dropdown</summary>
    public List<RoomDto> Rooms { get; set; } = new();

    /// <summary>แยกข้อความแท็กเป็นรายการ</summary>
    public List<string> ParseTags() =>
        (TagsText ?? string.Empty)
            .Split(new[] { ',', ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

    public TopicUpsertRequest ToRequest() => new()
    {
        Title = Title,
        Content = Content,
        RoomId = RoomId,
        Tags = ParseTags()
    };
}

/// <summary>ฟอร์มเข้าสู่ระบบ</summary>
public class LoginViewModel
{
    [Display(Name = "ชื่อผู้ใช้หรืออีเมล")]
    [Required(ErrorMessage = "กรุณากรอกชื่อผู้ใช้หรืออีเมล")]
    public string UsernameOrEmail { get; set; } = string.Empty;

    [Display(Name = "รหัสผ่าน")]
    [Required(ErrorMessage = "กรุณากรอกรหัสผ่าน")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "จดจำการเข้าสู่ระบบ")]
    public bool RememberMe { get; set; } = true;

    public string? ReturnUrl { get; set; }
}

/// <summary>ฟอร์มสมัครสมาชิก</summary>
public class RegisterViewModel
{
    [Display(Name = "ชื่อผู้ใช้ (ภาษาอังกฤษ)")]
    [Required(ErrorMessage = "กรุณากรอกชื่อผู้ใช้")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "ชื่อผู้ใช้ต้องยาว 3-50 ตัวอักษร")]
    [RegularExpression("^[a-zA-Z0-9_.]+$", ErrorMessage = "ชื่อผู้ใช้ใช้ได้เฉพาะ a-z, 0-9, _ และ .")]
    public string Username { get; set; } = string.Empty;

    [Display(Name = "อีเมล")]
    [Required(ErrorMessage = "กรุณากรอกอีเมล")]
    [EmailAddress(ErrorMessage = "รูปแบบอีเมลไม่ถูกต้อง")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "ชื่อที่แสดง")]
    [Required(ErrorMessage = "กรุณากรอกชื่อที่แสดง")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "ชื่อที่แสดงต้องยาว 2-100 ตัวอักษร")]
    public string DisplayName { get; set; } = string.Empty;

    [Display(Name = "รหัสผ่าน")]
    [Required(ErrorMessage = "กรุณากรอกรหัสผ่าน")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "รหัสผ่านต้องยาวอย่างน้อย 6 ตัวอักษร")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "ยืนยันรหัสผ่าน")]
    [Required(ErrorMessage = "กรุณายืนยันรหัสผ่าน")]
    [Compare(nameof(Password), ErrorMessage = "รหัสผ่านทั้งสองช่องไม่ตรงกัน")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

/// <summary>ข้อมูลสำหรับ Sidebar (ห้องและแท็กยอดนิยม)</summary>
public class SidebarViewModel
{
    public List<RoomDto> Rooms { get; set; } = new();
    public List<TagDto> Tags { get; set; } = new();
    public string? CurrentRoom { get; set; }
    public string? CurrentTag { get; set; }
}
