using Microsoft.EntityFrameworkCore;
using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<User?> GetByIdAsync(int id) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

    public Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail)
    {
        // เทียบแบบไม่สนตัวพิมพ์เล็ก/ใหญ่ (Username และ Email ถูกบันทึกเป็นตัวพิมพ์เล็กเสมอ)
        var key = usernameOrEmail.Trim().ToLowerInvariant();
        return _db.Users.FirstOrDefaultAsync(u => u.Username == key || u.Email == key);
    }

    public Task<bool> UsernameExistsAsync(string username) =>
        _db.Users.AnyAsync(u => u.Username == username);

    public Task<bool> EmailExistsAsync(string email) =>
        _db.Users.AnyAsync(u => u.Email == email);

    public async Task AddAsync(User user) => await _db.Users.AddAsync(user);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
