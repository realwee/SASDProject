using System.Net.Http.Headers;
using SASDProject.Web.Infrastructure;

namespace SASDProject.Web.Services;

/// <summary>
/// DelegatingHandler ที่แนบ JWT Token ของผู้ใช้ที่ล็อกอินอยู่ (เก็บไว้ใน Cookie Claim)
/// ไปกับทุก Request ที่ส่งไปยัง REST API แบบอัตโนมัติ
/// </summary>
public class BearerTokenHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public BearerTokenHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _httpContextAccessor.HttpContext?.User.GetAccessToken();
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
