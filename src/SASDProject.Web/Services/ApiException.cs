using System.Net;

namespace SASDProject.Web.Services;

/// <summary>
/// Exception ที่เกิดเมื่อ REST API ตอบกลับเป็น Error (4xx / 5xx)
/// เก็บ Status Code, ข้อความภาษาไทยจาก API และรายการ Validation Error (ถ้ามี) ไว้แสดงบนหน้าเว็บ
/// </summary>
public class ApiException : Exception
{
    public ApiException(HttpStatusCode statusCode, string message, IDictionary<string, string[]>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = errors ?? new Dictionary<string, string[]>();
    }

    public HttpStatusCode StatusCode { get; }

    /// <summary>Validation Error แยกตามชื่อ Field เช่น { "Title": ["กรุณากรอกหัวข้อกระทู้"] }</summary>
    public IDictionary<string, string[]> Errors { get; }
}
