using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SASDProject.Api.Infrastructure;
using SASDProject.Api.Services;
using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Controllers;

/// <summary>REST API สำหรับสมัครสมาชิก / เข้าสู่ระบบ</summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    /// <summary>สมัครสมาชิกใหม่ แล้วคืน JWT Token ให้ใช้งานได้ทันที</summary>
    [HttpPost("register")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request) =>
        Ok(await _auth.RegisterAsync(request));

    /// <summary>เข้าสู่ระบบด้วยชื่อผู้ใช้หรืออีเมล</summary>
    [HttpPost("login")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request) =>
        Ok(await _auth.LoginAsync(request));

    /// <summary>ดูข้อมูลผู้ใช้ที่ล็อกอินอยู่ (ต้องแนบ Bearer Token)</summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me() =>
        Ok(await _auth.GetCurrentUserAsync(User.GetUserId()));
}
