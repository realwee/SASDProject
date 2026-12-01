namespace SASDProject.Web.Infrastructure;

/// <summary>
/// Reverse Proxy ขนาดเล็ก: ส่งต่อทุก Request ที่ขึ้นต้นด้วย /api หรือ /swagger ไปยัง SASDProject.Api
///
/// เหตุผล: ตอน Deploy บน Render.com ตัว API รันอยู่ภายใน Container (localhost) ไม่ได้เปิดสู่ภายนอก
/// Middleware นี้ทำให้เปิด https://xxx.onrender.com/swagger เพื่อเดโม่ REST API ได้ผ่าน URL เดียวกับหน้าเว็บ
/// เปิด/ปิดได้ที่ ApiSettings:EnableProxy
/// </summary>
public class ApiProxyMiddleware
{
    public const string HttpClientName = "ApiProxy";

    private static readonly HashSet<string> SkippedHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Host", "Connection", "Transfer-Encoding", "Keep-Alive", "Upgrade", "Proxy-Connection"
    };

    private readonly RequestDelegate _next;
    private readonly IHttpClientFactory _httpClientFactory;

    public ApiProxyMiddleware(RequestDelegate next, IHttpClientFactory httpClientFactory)
    {
        _next = next;
        _httpClientFactory = httpClientFactory;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path;
        if (!path.StartsWithSegments("/api") && !path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        var client = _httpClientFactory.CreateClient(HttpClientName);
        var target = path + context.Request.QueryString;
        using var request = new HttpRequestMessage(new HttpMethod(context.Request.Method), target.TrimStart('/'));

        // คัดลอก Body (ถ้ามี)
        if (context.Request.ContentLength > 0 || context.Request.Headers.ContainsKey("Transfer-Encoding"))
        {
            request.Content = new StreamContent(context.Request.Body);
        }

        // คัดลอก Header จาก Browser ไปยัง API
        foreach (var header in context.Request.Headers)
        {
            if (SkippedHeaders.Contains(header.Key)) continue;
            if (!request.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray()))
            {
                request.Content?.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
            }
        }

        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, context.RequestAborted);

        // คัดลอก Status Code + Header + Body กลับไปยัง Browser
        context.Response.StatusCode = (int)response.StatusCode;
        foreach (var header in response.Headers.Concat(response.Content.Headers))
        {
            if (SkippedHeaders.Contains(header.Key)) continue;
            context.Response.Headers[header.Key] = header.Value.ToArray();
        }

        await response.Content.CopyToAsync(context.Response.Body, context.RequestAborted);
    }
}
