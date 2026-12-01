using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SASDProject.Shared.Dtos;
using SASDProject.Web.Infrastructure;
using SASDProject.Web.Models;
using SASDProject.Web.Services;

namespace SASDProject.Web.Controllers;

/// <summary>
/// สมัครสมาชิก / เข้าสู่ระบบ / ออกจากระบบ
/// ขั้นตอน: ส่งข้อมูลไปที่ API → ได้ JWT กลับมา → เก็บ JWT ไว้ใน Cookie (เข้ารหัส, HttpOnly)
/// จากนั้น BearerTokenHandler จะดึง JWT นี้ไปแนบกับทุก Request ที่เรียก API
/// </summary>
[Route("account")]
public class AccountController : BaseController
{
    private readonly IWebboardApiClient _api;

    public AccountController(IWebboardApiClient api)
    {
        _api = api;
    }

    [HttpGet("login")]
    public IActionResult Login(string? returnUrl) =>
        User.Identity?.IsAuthenticated == true
            ? LocalRedirect(SafeReturnUrl(returnUrl))
            : View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var auth = await _api.LoginAsync(new LoginRequest
            {
                UsernameOrEmail = model.UsernameOrEmail,
                Password = model.Password
            });

            await SignInAsync(auth, model.RememberMe);
            Flash("success", $"ยินดีต้อนรับ {auth.User.DisplayName}");
            return LocalRedirect(SafeReturnUrl(model.ReturnUrl));
        }
        catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.BadRequest)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet("register")]
    public IActionResult Register(string? returnUrl) => View(new RegisterViewModel { ReturnUrl = returnUrl });

    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var auth = await _api.RegisterAsync(new RegisterRequest
            {
                Username = model.Username,
                Email = model.Email,
                DisplayName = model.DisplayName,
                Password = model.Password
            });

            await SignInAsync(auth, isPersistent: true);
            Flash("success", "สมัครสมาชิกสำเร็จ ยินดีต้อนรับสู่ SASD Webboard!");
            return LocalRedirect(SafeReturnUrl(model.ReturnUrl));
        }
        catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.Conflict or System.Net.HttpStatusCode.BadRequest)
        {
            AddApiErrors(ModelState, ex);
            return View(model);
        }
    }

    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        Flash("info", "ออกจากระบบแล้ว");
        return Redirect("/");
    }

    [HttpGet("access-denied")]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        ViewData["ErrorMessage"] = "คุณไม่มีสิทธิ์เข้าถึงหน้านี้";
        return View("Error");
    }

    /// <summary>สร้าง Cookie การเข้าสู่ระบบ โดยเก็บข้อมูลผู้ใช้ + JWT ไว้เป็น Claims</summary>
    private async Task SignInAsync(AuthResponse auth, bool isPersistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, auth.User.Id.ToString()),
            new(ClaimTypes.Name, auth.User.DisplayName),
            new("username", auth.User.Username),
            new(ClaimTypes.Role, auth.User.Role),
            new(UserExtensions.AccessTokenClaim, auth.Token)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = isPersistent,
                // Cookie หมดอายุพร้อมกับ JWT
                ExpiresUtc = auth.ExpiresAt
            });
    }

    /// <summary>ป้องกัน Open Redirect: อนุญาตเฉพาะ URL ภายในเว็บเท่านั้น</summary>
    private string SafeReturnUrl(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "/";
}
