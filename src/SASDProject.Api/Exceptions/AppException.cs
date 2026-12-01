namespace SASDProject.Api.Exceptions;

/// <summary>
/// Exception ทางธุรกิจ (Business Rule) ที่ชั้น Service โยนออกมา
/// GlobalExceptionHandler จะแปลงเป็น HTTP Status Code และข้อความ (ProblemDetails) ให้อัตโนมัติ
/// ทำให้ Controller ไม่ต้องเขียน try/catch ซ้ำทุกเมธอด
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }

    public int StatusCode { get; }
}

/// <summary>404 ไม่พบข้อมูล</summary>
public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message, StatusCodes.Status404NotFound) { }
}

/// <summary>403 ไม่มีสิทธิ์ (เช่น แก้ไขกระทู้ของคนอื่น)</summary>
public class ForbiddenException : AppException
{
    public ForbiddenException(string message) : base(message, StatusCodes.Status403Forbidden) { }
}

/// <summary>409 ข้อมูลซ้ำ (เช่น ชื่อผู้ใช้นี้มีคนใช้แล้ว)</summary>
public class ConflictException : AppException
{
    public ConflictException(string message) : base(message, StatusCodes.Status409Conflict) { }
}

/// <summary>400 ข้อมูลไม่ถูกต้องตามกฎทางธุรกิจ</summary>
public class BadRequestException : AppException
{
    public BadRequestException(string message) : base(message, StatusCodes.Status400BadRequest) { }
}

/// <summary>401 ยืนยันตัวตนไม่ผ่าน (เช่น รหัสผ่านผิด)</summary>
public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message) : base(message, StatusCodes.Status401Unauthorized) { }
}
