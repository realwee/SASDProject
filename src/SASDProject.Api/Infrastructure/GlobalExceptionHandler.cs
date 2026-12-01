using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SASDProject.Api.Exceptions;

namespace SASDProject.Api.Infrastructure;

/// <summary>
/// จัดการ Exception ทุกตัวที่หลุดออกมาจาก Controller/Service แล้วตอบกลับเป็น JSON มาตรฐาน (RFC 7807 ProblemDetails)
/// - AppException  → ใช้ Status Code และข้อความภาษาไทยที่ Service กำหนด
/// - Exception อื่น → 500 พร้อมข้อความกลาง ๆ (ไม่เปิดเผยรายละเอียดภายในระบบ)
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetailsService)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        int statusCode;
        string detail;

        if (exception is AppException appException)
        {
            statusCode = appException.StatusCode;
            detail = appException.Message;
        }
        else
        {
            _logger.LogError(exception, "Unhandled exception on {Path}", httpContext.Request.Path);
            statusCode = StatusCodes.Status500InternalServerError;
            detail = "เกิดข้อผิดพลาดภายในระบบ กรุณาลองใหม่อีกครั้ง";
        }

        httpContext.Response.StatusCode = statusCode;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = ReasonTitle(statusCode),
                Detail = detail
            }
        });
    }

    private static string ReasonTitle(int statusCode) => statusCode switch
    {
        400 => "Bad Request",
        401 => "Unauthorized",
        403 => "Forbidden",
        404 => "Not Found",
        409 => "Conflict",
        _ => "Internal Server Error"
    };
}
