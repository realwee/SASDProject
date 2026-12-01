using SASDProject.DataAccess.Entities;
using SASDProject.DataAccess.Models;

namespace SASDProject.DataAccess.Repositories;

/// <summary>Repository สำหรับข้อมูลห้อง (หมวดหมู่)</summary>
public interface IRoomRepository
{
    Task<List<RoomWithTopicCount>> GetAllWithTopicCountAsync();
    Task<RoomWithTopicCount?> GetBySlugAsync(string slug);
    Task<bool> ExistsAsync(int id);
}
