using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess.Models;

/// <summary>
/// โมเดลผลลัพธ์ของ Query ในชั้น Data Access
/// ใช้ส่ง Entity พร้อมค่าที่นับได้จากฐานข้อมูล (เช่น จำนวนกระทู้) ให้ชั้น Service
/// โดยไม่ต้องโหลดข้อมูลลูกทั้งหมดขึ้นมานับในหน่วยความจำ
/// </summary>
public record RoomWithTopicCount(Room Room, int TopicCount);

public record TagWithTopicCount(Tag Tag, int TopicCount);

public record TopicWithCommentCount(Topic Topic, int CommentCount);

/// <summary>เงื่อนไขการค้นหากระทู้ที่ชั้น Service ส่งเข้ามา</summary>
public class TopicFilter
{
    public string? RoomSlug { get; set; }
    public string? TagName { get; set; }
    public string? Search { get; set; }
    public int? AuthorId { get; set; }
    public int Skip { get; set; }
    public int Take { get; set; } = 10;
}
