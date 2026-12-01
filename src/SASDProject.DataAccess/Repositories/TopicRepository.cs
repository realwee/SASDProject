using Microsoft.EntityFrameworkCore;
using SASDProject.DataAccess.Entities;
using SASDProject.DataAccess.Models;

namespace SASDProject.DataAccess.Repositories;

public class TopicRepository : ITopicRepository
{
    private readonly AppDbContext _db;

    public TopicRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<TopicWithCommentCount> Items, int TotalCount)> SearchAsync(TopicFilter filter)
    {
        IQueryable<Topic> query = _db.Topics.AsNoTracking();

        // ---------- ใส่เงื่อนไขกรองทีละข้อ (สร้างเป็น WHERE ใน SQL) ----------
        if (!string.IsNullOrWhiteSpace(filter.RoomSlug))
        {
            query = query.Where(t => t.Room.Slug == filter.RoomSlug);
        }

        if (!string.IsNullOrWhiteSpace(filter.TagName))
        {
            // Many-to-Many: กระทู้ที่มีแท็กชื่อนี้อย่างน้อย 1 รายการ
            query = query.Where(t => t.TopicTags.Any(tt => tt.Tag.Name == filter.TagName));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            // ILIKE = ค้นหาแบบไม่สนตัวพิมพ์เล็ก/ใหญ่ของ PostgreSQL
            var pattern = $"%{filter.Search.Trim()}%";
            query = query.Where(t => EF.Functions.ILike(t.Title, pattern) || EF.Functions.ILike(t.Content, pattern));
        }

        if (filter.AuthorId.HasValue)
        {
            query = query.Where(t => t.AuthorId == filter.AuthorId.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(t => t.IsPinned)
            .ThenByDescending(t => t.CreatedAt)
            .Skip(filter.Skip)
            .Take(filter.Take)
            .Include(t => t.Room)
            .Include(t => t.Author)
            .Include(t => t.TopicTags).ThenInclude(tt => tt.Tag)
            .Select(t => new TopicWithCommentCount(t, t.Comments.Count))
            .AsSplitQuery()
            .ToListAsync();

        return (items, totalCount);
    }

    public Task<Topic?> GetDetailAsync(int id) =>
        _db.Topics.AsNoTracking()
           .Include(t => t.Room)
           .Include(t => t.Author)
           .Include(t => t.TopicTags).ThenInclude(tt => tt.Tag)
           // ดึงความเห็นทุกชั้นของกระทู้แบบแบน (flat) ใน Query เดียว แล้วไปประกอบเป็นต้นไม้ในชั้น Service
           .Include(t => t.Comments).ThenInclude(c => c.Author)
           .AsSplitQuery()
           .FirstOrDefaultAsync(t => t.Id == id);

    public Task<Topic?> GetForUpdateAsync(int id) =>
        _db.Topics
           .Include(t => t.TopicTags)
           .FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> ExistsAsync(int id) => _db.Topics.AnyAsync(t => t.Id == id);

    public Task IncrementViewCountAsync(int id) =>
        _db.Topics.Where(t => t.Id == id)
           .ExecuteUpdateAsync(s => s.SetProperty(t => t.ViewCount, t => t.ViewCount + 1));

    public async Task AddAsync(Topic topic) => await _db.Topics.AddAsync(topic);

    public void Remove(Topic topic) => _db.Topics.Remove(topic);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
