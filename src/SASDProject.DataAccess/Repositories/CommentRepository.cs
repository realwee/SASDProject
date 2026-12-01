using Microsoft.EntityFrameworkCore;
using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly AppDbContext _db;

    public CommentRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Comment?> GetByIdAsync(int id) =>
        _db.Comments.FirstOrDefaultAsync(c => c.Id == id);

    public Task<Comment?> GetWithAuthorAsync(int id) =>
        _db.Comments.AsNoTracking()
           .Include(c => c.Author)
           .FirstOrDefaultAsync(c => c.Id == id);

    public async Task AddAsync(Comment comment) => await _db.Comments.AddAsync(comment);

    // ความเห็นย่อยที่อยู่ใต้ความเห็นนี้จะถูกลบตามโดยฐานข้อมูล (ON DELETE CASCADE)
    public void Remove(Comment comment) => _db.Comments.Remove(comment);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
