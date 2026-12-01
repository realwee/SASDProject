using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SASDProject.Api.Exceptions;
using SASDProject.Api.Infrastructure;
using SASDProject.Api.Settings;
using SASDProject.DataAccess.Entities;
using SASDProject.DataAccess.Repositories;
using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly JwtSettings _jwt;

    public AuthService(IUserRepository users, IPasswordHasher<User> passwordHasher, IOptions<JwtSettings> jwt)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _jwt = jwt.Value;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // เก็บ Username/Email เป็นตัวพิมพ์เล็กเสมอ เพื่อให้ล็อกอินได้โดยไม่สนตัวพิมพ์
        var username = request.Username.Trim().ToLowerInvariant();
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _users.UsernameExistsAsync(username))
        {
            throw new ConflictException("ชื่อผู้ใช้นี้มีผู้ใช้งานแล้ว");
        }

        if (await _users.EmailExistsAsync(email))
        {
            throw new ConflictException("อีเมลนี้ถูกใช้สมัครสมาชิกแล้ว");
        }

        var user = new User
        {
            Username = username,
            Email = email,
            DisplayName = request.DisplayName.Trim(),
            Role = UserRole.Member
        };

        // Hash รหัสผ่านด้วย PBKDF2 (PasswordHasher ของ ASP.NET Core Identity) ไม่เก็บรหัสผ่านจริง
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        await _users.AddAsync(user);
        await _users.SaveChangesAsync();

        return CreateAuthResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _users.GetByUsernameOrEmailAsync(request.UsernameOrEmail);

        // ใช้ข้อความเดียวกันทั้งกรณีไม่พบผู้ใช้และรหัสผ่านผิด เพื่อไม่ให้เดาได้ว่ามีบัญชีนี้หรือไม่
        const string invalidMessage = "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง";
        if (user is null)
        {
            throw new UnauthorizedException(invalidMessage);
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedException(invalidMessage);
        }

        // ถ้าอัลกอริทึม Hash ถูกอัปเกรด ให้ Hash ใหม่แล้วบันทึกทับ
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _users.SaveChangesAsync();
        }

        return CreateAuthResponse(user);
    }

    public async Task<UserDto> GetCurrentUserAsync(int userId)
    {
        var user = await _users.GetByIdAsync(userId)
                   ?? throw new NotFoundException("ไม่พบผู้ใช้");
        return user.ToDto();
    }

    /// <summary>สร้าง JWT Token ที่มี Claim: sub (Id), name, role</summary>
    private AuthResponse CreateAuthResponse(User user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwt.ExpiresInMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = expiresAt,
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimsPrincipalExtensions.UserIdClaim, user.Id.ToString()),
                new Claim(ClaimsPrincipalExtensions.NameClaim, user.DisplayName),
                new Claim(ClaimsPrincipalExtensions.RoleClaim, user.Role.ToString()),
                new Claim("username", user.Username)
            }),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);

        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = user.ToDto()
        };
    }
}
