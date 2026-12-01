using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess.Repositories;

/// <summary>Repository สำหรับข้อมูลความเห็น</summary>
public interface ICommentRepository
{
    /// <summary>ดึงความเห็นแบบ Tracking สำหรับแก้ไข/ลบ</summary>
    Task<Comment?> GetByIdAsync(int id);

    /// <summary>ดึงความเห็นพร้อมชื่อผู้เขียน (ใช้ตอบกลับหลังสร้าง/แก้ไข)</summary>
    Task<Comment?> GetWithAuthorAsync(int id);

    Task AddAsync(Comment comment);
    void Remove(Comment comment);
    Task SaveChangesAsync();
}
