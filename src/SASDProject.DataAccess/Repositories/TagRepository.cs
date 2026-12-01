using Microsoft.EntityFrameworkCore;
using SASDProject.DataAccess.Entities;
using SASDProject.DataAccess.Models;

namespace SASDProject.DataAccess.Repositories;

public class TagRepository : ITagRepository
{
    private readonly AppDbContext _db;

    public TagRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<TagWithTopicCount>> GetAllWithTopicCountAsync() =>
        _db.Tags.AsNoTracking()
           // เรียงก่อนแล้วค่อย Select เป็น record เพราะ EF Core แปลงการเรียงตาม property ของ record เป็น SQL ไม่ได้
           .OrderByDescending(t => t.TopicTags.Count).ThenBy(t => t.Name)
           .Select(t => new TagWithTopicCount(t, t.TopicTags.Count))
           .ToListAsync();

    public async Task<List<Tag>> GetOrCreateAsync(IEnumerable<string> names)
    {
        var nameList = names.Distinct().ToList();
        if (nameList.Count == 0)
        {
            return new List<Tag>();
        }

        // ดึงแท็กที่มีอยู่แล้วในฐานข้อมูล
        var existing = await _db.Tags.Where(t => nameList.Contains(t.Name)).ToListAsync();

        // สร้างแท็กใหม่สำหรับชื่อที่ยังไม่มี
        var newTags = nameList
            .Where(n => existing.All(e => e.Name != n))
            .Select(n => new Tag { Name = n })
            .ToList();

        await _db.Tags.AddRangeAsync(newTags);

        return existing.Concat(newTags).ToList();
    }
}
