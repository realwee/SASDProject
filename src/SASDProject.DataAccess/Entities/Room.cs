namespace SASDProject.DataAccess.Entities;

/// <summary>
/// ห้อง / หมวดหมู่ของกระทู้ เช่น ห้องเทคโนโลยี, ห้องพูดคุยทั่วไป, ห้องการเรียน
/// ความสัมพันธ์: Room 1 ---- * Topic (One-to-Many)
/// </summary>
public class Room : BaseEntity
{
    /// <summary>ชื่อห้องที่แสดงผล เช่น "ห้องเทคโนโลยี" (ห้ามซ้ำ)</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// ชื่อห้องสำหรับใช้ใน URL เป็นภาษาอังกฤษตัวเล็ก เช่น "technology"
    /// ทำให้ลิงก์อ่านง่าย เช่น /rooms/technology (ห้ามซ้ำ)
    /// </summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>คำอธิบายห้อง</summary>
    public string? Description { get; set; }

    /// <summary>ชื่อไอคอนของ Bootstrap Icons เช่น "bi-cpu" ใช้แสดงในหน้า UI</summary>
    public string? Icon { get; set; }

    /// <summary>ลำดับการแสดงผลของห้อง (น้อยแสดงก่อน)</summary>
    public int DisplayOrder { get; set; }

    // ---------- Navigation Properties ----------

    /// <summary>กระทู้ทั้งหมดในห้องนี้</summary>
    public ICollection<Topic> Topics { get; set; } = new List<Topic>();
}
