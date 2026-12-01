namespace SASDProject.DataAccess.Entities;

/// <summary>
/// ตารางกลาง (Join Table) ของความสัมพันธ์ Many-to-Many ระหว่าง Topic กับ Tag
/// ใช้ Composite Primary Key (TopicId, TagId) ทำให้กระทู้เดียวติดแท็กเดิมซ้ำไม่ได้
///
/// เหตุผลที่สร้างเป็น Entity แยก (แทนการให้ EF Core สร้างตารางกลางให้เองอัตโนมัติ):
/// เพื่อให้เห็นตาราง TopicTags ชัดเจนใน ER Diagram ตามที่โจทย์กำหนด
/// และสามารถเก็บข้อมูลเพิ่มได้ เช่น วันที่ติดแท็ก
/// </summary>
public class TopicTag
{
    public int TopicId { get; set; }

    public int TagId { get; set; }

    /// <summary>วันเวลาที่ติดแท็กนี้ให้กระทู้ (UTC)</summary>
    public DateTime TaggedAt { get; set; }

    // ---------- Navigation Properties ----------

    public Topic Topic { get; set; } = null!;

    public Tag Tag { get; set; } = null!;
}
