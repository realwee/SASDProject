using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Services;

/// <summary>Business Logic ของการสมัครสมาชิกและเข้าสู่ระบบ</summary>
public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<UserDto> GetCurrentUserAsync(int userId);
}
