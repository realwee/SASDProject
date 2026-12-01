namespace SASDProject.DataAccess.Entities;

/// <summary>
/// แท็กของกระทู้ เช่น #คำถาม #รีวิว #ข่าวสาร
/// ความสัมพันธ์: Tag * ---- * Topic (Many-to-Many ผ่านตารางกลาง TopicTag)
/// </summary>
public class Tag : BaseEntity
{
    /// <summary>ชื่อแท็ก (ไม่รวมเครื่องหมาย #) เช่น "คำถาม" (ห้ามซ้ำ)</summary>
    public string Name { get; set; } = string.Empty;

    // ---------- Navigation Properties ----------

    public ICollection<TopicTag> TopicTags { get; set; } = new List<TopicTag>();
}
