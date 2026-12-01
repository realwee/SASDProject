using System.ComponentModel.DataAnnotations;

namespace SASDProject.Shared.Dtos;

/// <summary>ข้อมูลกระทู้แบบย่อ สำหรับแสดงในหน้ารายการ</summary>
public class TopicSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    /// <summary>เนื้อหาย่อ (ตัดไม่เกิน 200 ตัวอักษร)</summary>
    public string Excerpt { get; set; } = string.Empty;

    public int RoomId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public string RoomSlug { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int ViewCount { get; set; }
    public int CommentCount { get; set; }
    public bool IsPinned { get; set; }
    public List<string> Tags { get; set; } = new();
}

/// <summary>ข้อมูลกระทู้แบบเต็ม พร้อมความเห็นทั้งหมดในรูปแบบต้นไม้ (Nested)</summary>
public class TopicDetailDto : TopicSummaryDto
{
    public string Content { get; set; } = string.Empty;

    /// <summary>เฉพาะความเห็นหลัก ความเห็นย่อยอยู่ใน Replies ของแต่ละความเห็น</summary>
    public List<CommentDto> Comments { get; set; } = new();
}

/// <summary>ข้อมูลสำหรับสร้างหรือแก้ไขกระทู้</summary>
public class TopicUpsertRequest
{
    [Required(ErrorMessage = "กรุณากรอกหัวข้อกระทู้")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "หัวข้อต้องยาว 5-200 ตัวอักษร")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณากรอกเนื้อหากระทู้")]
    [StringLength(20000, MinimumLength = 10, ErrorMessage = "เนื้อหาต้องยาวอย่างน้อย 10 ตัวอักษร")]
    public string Content { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "กรุณาเลือกห้อง")]
    public int RoomId { get; set; }

    /// <summary>รายชื่อแท็ก (มีหรือไม่มี # นำหน้าก็ได้) สูงสุด 5 แท็ก</summary>
    [MaxLength(5, ErrorMessage = "ติดแท็กได้สูงสุด 5 แท็ก")]
    public List<string> Tags { get; set; } = new();
}

/// <summary>เงื่อนไขการค้นหา/กรองกระทู้ (ส่งมาทาง Query String)</summary>
public class TopicQuery
{
    /// <summary>กรองตามห้อง (slug ของห้อง)</summary>
    public string? Room { get; set; }

    /// <summary>กรองตามชื่อแท็ก</summary>
    public string? Tag { get; set; }

    /// <summary>คำค้นหาในหัวข้อหรือเนื้อหา</summary>
    public string? Search { get; set; }

    /// <summary>กรองตามผู้ตั้งกระทู้</summary>
    public int? AuthorId { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
