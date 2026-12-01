namespace SASDProject.DataAccess.Entities;

/// <summary>
/// ความคิดเห็นในกระทู้ รองรับ Nested Comment (ตอบกลับความเห็นซ้อนกันได้หลายชั้น)
/// ความสัมพันธ์:
///   - Topic   1 ---- * Comment
///   - User    1 ---- * Comment
///   - Comment 1 ---- * Comment (Self-Referencing ผ่าน ParentCommentId)
///
/// ถ้า ParentCommentId เป็น null แปลว่าเป็น "ความเห็นหลัก" ที่ตอบกระทู้โดยตรง
/// ถ้ามีค่า แปลว่าเป็น "ความเห็นย่อย" ที่ตอบกลับความเห็นนั้น
/// </summary>
public class Comment : BaseEntity
{
    /// <summary>ข้อความของความเห็น</summary>
    public string Content { get; set; } = string.Empty;

    // ---------- Foreign Keys ----------

    /// <summary>FK ไปยังกระทู้ที่ความเห็นนี้อยู่</summary>
    public int TopicId { get; set; }

    /// <summary>FK ไปยังผู้เขียนความเห็น</summary>
    public int AuthorId { get; set; }

    /// <summary>FK ไปยังความเห็นแม่ (null = ความเห็นหลัก)</summary>
    public int? ParentCommentId { get; set; }

    // ---------- Navigation Properties ----------

    public Topic Topic { get; set; } = null!;

    public User Author { get; set; } = null!;

    /// <summary>ความเห็นแม่ที่ความเห็นนี้ตอบกลับ</summary>
    public Comment? ParentComment { get; set; }

    /// <summary>ความเห็นย่อยที่ตอบกลับความเห็นนี้</summary>
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
}
