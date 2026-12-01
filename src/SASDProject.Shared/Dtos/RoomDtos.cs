namespace SASDProject.Shared.Dtos;

/// <summary>ข้อมูลห้อง พร้อมจำนวนกระทู้ในห้อง</summary>
public class RoomDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public int TopicCount { get; set; }
}
