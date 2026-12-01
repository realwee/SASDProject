using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SASDProject.Api.Infrastructure;
using SASDProject.Api.Services;
using SASDProject.Api.Settings;
using SASDProject.DataAccess;
using SASDProject.DataAccess.Entities;
using SASDProject.DataAccess.Seed;

var builder = WebApplication.CreateBuilder(args);

// =====================================================================
// 1) Data Access Layer: เชื่อม PostgreSQL (Local หรือ Neon.tech)
// =====================================================================
var connectionString = ConnectionStringHelper.Resolve(builder.Configuration);
builder.Services.AddDataAccess(connectionString);

// =====================================================================
// 2) Business Logic Layer: ลงทะเบียน Service ทั้งหมดเข้า Dependency Injection
// =====================================================================
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddScoped<ITopicService, TopicService>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

// =====================================================================
// 3) JWT Authentication
// =====================================================================
var jwtSection = builder.Configuration.GetSection(JwtSettings.SectionName);
builder.Services.Configure<JwtSettings>(jwtSection);
var jwtSettings = jwtSection.Get<JwtSettings>() ?? new JwtSettings();

if (string.IsNullOrWhiteSpace(jwtSettings.Key) || jwtSettings.Key.Length < 32)
{
    // ถ้าไม่ได้ตั้ง Jwt:Key ไว้ จะสุ่ม Key ชั่วคราวให้ (ผู้ใช้ต้องล็อกอินใหม่ทุกครั้งที่ Server รีสตาร์ต)
    // บน Production ควรตั้ง Environment Variable: Jwt__Key
    jwtSettings.Key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
    builder.Services.PostConfigure<JwtSettings>(s => s.Key = jwtSettings.Key);
    Console.WriteLine("[WARN] Jwt:Key ไม่ได้ตั้งค่าไว้ ระบบสุ่ม Key ชั่วคราวให้แทน");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // ใช้ชื่อ Claim ตามมาตรฐาน JWT (sub, name, role) โดยไม่แปลงเป็นชื่อยาวของ .NET
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = ClaimsPrincipalExtensions.NameClaim,
            RoleClaimType = ClaimsPrincipalExtensions.RoleClaim
        };
    });
builder.Services.AddAuthorization();

// =====================================================================
// 4) CORS: อนุญาตให้หน้าเว็บ (หรือ Frontend อื่น) เรียก API ข้ามโดเมนได้
// =====================================================================
const string CorsPolicy = "WebClient";
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins);
        }
        else
        {
            policy.AllowAnyOrigin(); // ไม่ได้กำหนด Origin ไว้ = อนุญาตทุกที่ (เหมาะกับการเดโม่)
        }

        policy.AllowAnyHeader().AllowAnyMethod();
    });
});

// =====================================================================
// 5) Controllers, Error Handling, Swagger
// =====================================================================
builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SASD Webboard API",
        Version = "v1",
        Description = "REST API ของระบบเว็บบอร์ด (Domain Layer) สำหรับรายวิชา SASD"
    });

    // ปุ่ม Authorize ใน Swagger: วาง JWT Token ที่ได้จาก /api/auth/login เพื่อทดสอบ API ที่ต้องล็อกอิน
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "วาง JWT Token (ไม่ต้องพิมพ์คำว่า Bearer)"
    });
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

builder.Services.AddHealthChecks();

var app = builder.Build();

// =====================================================================
// 6) Auto-Migrate + Seed Data ตอนเริ่มรัน
//    ทำให้ Deploy ขึ้น Cloud ครั้งแรกแล้วได้ตาราง + ข้อมูลตัวอย่างทันที ไม่ต้องรันคำสั่งเอง
// =====================================================================
if (app.Configuration.GetValue("Database:AutoMigrate", true))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    logger.LogInformation("Applying database migrations...");
    await db.Database.MigrateAsync();

    if (app.Configuration.GetValue("Database:SeedDemoData", true))
    {
        await DataSeeder.SeedAsync(db, password => hasher.HashPassword(new User(), password));
        logger.LogInformation("Database is ready (migrations + seed data).");
    }
}

// =====================================================================
// 7) HTTP Pipeline
// =====================================================================
app.UseExceptionHandler();
app.UseStatusCodePages();

// เปิด Swagger UI ไว้ทุก Environment เพื่อใช้เดโม่ API (ปิดได้ด้วย Swagger:Enabled=false)
if (app.Configuration.GetValue("Swagger:Enabled", true))
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SASD Webboard API v1");
        c.DocumentTitle = "SASD Webboard API";
    });
}

app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();
