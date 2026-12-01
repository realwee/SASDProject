using SASDProject.DataAccess.Entities;
using SASDProject.DataAccess.Models;

namespace SASDProject.DataAccess.Repositories;

/// <summary>Repository สำหรับข้อมูลกระทู้</summary>
public interface ITopicRepository
{
    /// <summary>ค้นหา/กรองกระทู้ แบ่งหน้า เรียงกระทู้ปักหมุดก่อน แล้วตามด้วยกระทู้ใหม่ล่าสุด</summary>
    Task<(List<TopicWithCommentCount> Items, int TotalCount)> SearchAsync(TopicFilter filter);

    /// <summary>ดึงกระทู้พร้อมข้อมูลทั้งหมด (ห้อง, ผู้ตั้ง, แท็ก, ความเห็นทุกชั้น) สำหรับหน้าอ่านกระทู้</summary>
    Task<Topic?> GetDetailAsync(int id);

    /// <summary>ดึงกระทู้แบบ Tracking (พร้อมแท็ก) สำหรับแก้ไข/ลบ</summary>
    Task<Topic?> GetForUpdateAsync(int id);

    Task<bool> ExistsAsync(int id);

    /// <summary>เพิ่มยอดเข้าชม +1 ด้วยคำสั่ง UPDATE ตรงในฐานข้อมูล (ไม่ต้องโหลด Entity)</summary>
    Task IncrementViewCountAsync(int id);

    Task AddAsync(Topic topic);
    void Remove(Topic topic);
    Task SaveChangesAsync();
}
