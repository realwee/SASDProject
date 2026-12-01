using System.ComponentModel.DataAnnotations;

namespace SASDProject.Shared.Dtos;

/// <summary>ข้อมูลความเห็น พร้อมความเห็นย่อย (Replies) ซ้อนกันเป็นต้นไม้</summary>
public class CommentDto
{
    public int Id { get; set; }
    public int TopicId { get; set; }
    public int? ParentCommentId { get; set; }
    public string Content { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<CommentDto> Replies { get; set; } = new();
}

/// <summary>ข้อมูลสำหรับเขียนความเห็นใหม่ (ถ้ามี ParentCommentId = ตอบกลับความเห็นนั้น)</summary>
public class CreateCommentRequest
{
    [Required(ErrorMessage = "กรุณาพิมพ์ความเห็น")]
    [StringLength(5000, MinimumLength = 1, ErrorMessage = "ความเห็นยาวได้ไม่เกิน 5000 ตัวอักษร")]
    public string Content { get; set; } = string.Empty;

    public int? ParentCommentId { get; set; }
}

/// <summary>ข้อมูลสำหรับแก้ไขความเห็น</summary>
public class UpdateCommentRequest
{
    [Required(ErrorMessage = "กรุณาพิมพ์ความเห็น")]
    [StringLength(5000, MinimumLength = 1, ErrorMessage = "ความเห็นยาวได้ไม่เกิน 5000 ตัวอักษร")]
    public string Content { get; set; } = string.Empty;
}
