namespace SASDProject.DataAccess.Entities;

/// <summary>
/// กระทู้ (หัวข้อสนทนา)
/// ความสัมพันธ์:
///   - Room  1 ---- * Topic   (กระทู้อยู่ในห้องเดียว)
///   - User  1 ---- * Topic   (กระทู้มีผู้ตั้งคนเดียว)
///   - Topic 1 ---- * Comment (กระทู้มีได้หลายความเห็น)
///   - Topic * ---- * Tag     (Many-to-Many ผ่านตารางกลาง TopicTag)
/// </summary>
public class Topic : BaseEntity
{
    /// <summary>หัวข้อกระทู้</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>เนื้อหากระทู้</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>จำนวนครั้งที่มีคนเปิดอ่านกระทู้</summary>
    public int ViewCount { get; set; }

    /// <summary>ปักหมุดกระทู้ไว้ด้านบนสุดของห้อง (ใช้โดย Admin)</summary>
    public bool IsPinned { get; set; }

    // ---------- Foreign Keys ----------

    /// <summary>FK ไปยังห้องที่กระทู้นี้อยู่</summary>
    public int RoomId { get; set; }

    /// <summary>FK ไปยังผู้ตั้งกระทู้</summary>
    public int AuthorId { get; set; }

    // ---------- Navigation Properties ----------

    public Room Room { get; set; } = null!;

    public User Author { get; set; } = null!;

    /// <summary>ความเห็นทั้งหมดในกระทู้ (ทั้งความเห็นหลักและความเห็นย่อย)</summary>
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    /// <summary>รายการ Tag ของกระทู้ ผ่านตารางกลาง TopicTag</summary>
    public ICollection<TopicTag> TopicTags { get; set; } = new List<TopicTag>();
}
