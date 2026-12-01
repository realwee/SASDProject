using Microsoft.EntityFrameworkCore;
using SASDProject.DataAccess.Models;

namespace SASDProject.DataAccess.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly AppDbContext _db;

    public RoomRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<RoomWithTopicCount>> GetAllWithTopicCountAsync() =>
        _db.Rooms.AsNoTracking()
           .OrderBy(r => r.DisplayOrder).ThenBy(r => r.Name)
           // นับจำนวนกระทู้ด้วย SQL COUNT ในฐานข้อมูลโดยตรง ไม่ต้องโหลดกระทู้ขึ้นมาทั้งหมด
           .Select(r => new RoomWithTopicCount(r, r.Topics.Count))
           .ToListAsync();

    public Task<RoomWithTopicCount?> GetBySlugAsync(string slug) =>
        _db.Rooms.AsNoTracking()
           .Where(r => r.Slug == slug)
           .Select(r => new RoomWithTopicCount(r, r.Topics.Count))
           .FirstOrDefaultAsync();

    public Task<bool> ExistsAsync(int id) => _db.Rooms.AnyAsync(r => r.Id == id);
}
