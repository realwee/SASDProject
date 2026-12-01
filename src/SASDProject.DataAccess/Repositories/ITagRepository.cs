using SASDProject.DataAccess.Entities;
using SASDProject.DataAccess.Models;

namespace SASDProject.DataAccess.Repositories;

/// <summary>Repository สำหรับข้อมูลแท็ก</summary>
public interface ITagRepository
{
    Task<List<TagWithTopicCount>> GetAllWithTopicCountAsync();

    /// <summary>
    /// คืนรายการ Tag ตามชื่อที่ส่งมา ถ้าแท็กไหนยังไม่มีในระบบจะสร้างใหม่ให้ (ยังไม่ SaveChanges)
    /// </summary>
    Task<List<Tag>> GetOrCreateAsync(IEnumerable<string> names);
}
