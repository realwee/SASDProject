namespace SASDProject.DataAccess.Entities;

/// <summary>
/// คลาสแม่ของทุก Entity ที่มีคีย์หลักเป็นตัวเลขและต้องเก็บวันเวลาสร้าง/แก้ไข
/// ค่า CreatedAt และ UpdatedAt จะถูกกำหนดให้อัตโนมัติใน AppDbContext.SaveChanges()
/// จึงไม่ต้องเซ็ตเองในชั้น Service
/// </summary>
public abstract class BaseEntity
{
    /// <summary>คีย์หลัก (Primary Key) แบบ Auto Increment (PostgreSQL identity column)</summary>
    public int Id { get; set; }

    /// <summary>วันเวลาที่สร้างข้อมูล เก็บเป็น UTC (PostgreSQL: timestamp with time zone)</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>วันเวลาที่แก้ไขล่าสุด เป็น null ถ้ายังไม่เคยแก้ไข</summary>
    public DateTime? UpdatedAt { get; set; }
}
