using SASDProject.DataAccess.Entities;

namespace SASDProject.DataAccess.Repositories;

/// <summary>Repository สำหรับจัดการข้อมูลผู้ใช้ในฐานข้อมูล</summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail);
    Task<bool> UsernameExistsAsync(string username);
    Task<bool> EmailExistsAsync(string email);
    Task AddAsync(User user);
    Task SaveChangesAsync();
}
