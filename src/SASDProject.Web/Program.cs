using Microsoft.AspNetCore.Authentication.Cookies;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.WebEncoders;
using SASDProject.Web.Infrastructure;
using SASDProject.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// =====================================================================
// 1) MVC + จัดการ Error จาก API แบบรวมศูนย์
// =====================================================================
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ApiExceptionFilter>();
});

// ให้ Razor แสดงภาษาไทยเป็นตัวอักษรจริงใน HTML (ค่าเริ่มต้นจะแปลงเป็นรหัส &#xE2B; ทำให้อ่าน Source ยาก)
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// =====================================================================
// 2) HttpClient สำหรับเรียก REST API (Presentation Layer → Domain Layer)
// =====================================================================
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
                 ?? throw new InvalidOperationException("กรุณาตั้งค่า ApiSettings:BaseUrl ใน appsettings.json");
if (!apiBaseUrl.EndsWith('/'))
{
    apiBaseUrl += "/";
}

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<BearerTokenHandler>();

builder.Services
    .AddHttpClient<IWebboardApiClient, WebboardApiClient>(client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);
        client.Timeout = TimeSpan.FromSeconds(60); // เผื่อเวลาฐานข้อมูล Cloud ตื่นจาก Sleep
    })
    .AddHttpMessageHandler<BearerTokenHandler>();

// HttpClient สำหรับ Reverse Proxy /api และ /swagger
builder.Services.AddHttpClient(ApiProxyMiddleware.HttpClientName, client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(60);
});

// =====================================================================
// 3) Cookie Authentication (เก็บ JWT ที่ได้จาก API ไว้ใน Cookie)
// =====================================================================
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/account/login";
        options.LogoutPath = "/account/logout";
        options.AccessDeniedPath = "/account/access-denied";
        options.Cookie.Name = "SASDWebboard.Auth";
        options.Cookie.HttpOnly = true;
        options.SlidingExpiration = false;
    });
builder.Services.AddAuthorization();

// ตอนอยู่หลัง Load Balancer ของ Render.com ให้เชื่อ Header X-Forwarded-* (รู้ว่าผู้ใช้เข้ามาทาง https)
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

// =====================================================================
// 4) HTTP Pipeline
// =====================================================================
app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found");

// ส่งต่อ /api/* และ /swagger/* ไปยัง Web API (สำหรับเดโม่ Swagger ผ่าน URL เดียวกับหน้าเว็บ)
if (app.Configuration.GetValue("ApiSettings:EnableProxy", true))
{
    app.UseMiddleware<ApiProxyMiddleware>();
}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();
app.MapGet("/health", () => Results.Ok("Healthy"));

app.Run();
