namespace SASDProject.Shared.Dtos;

/// <summary>ข้อมูลแท็ก พร้อมจำนวนกระทู้ที่ใช้แท็กนี้</summary>
public class TagDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TopicCount { get; set; }
}
