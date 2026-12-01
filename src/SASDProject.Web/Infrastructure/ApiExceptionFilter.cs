using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using SASDProject.Web.Services;

namespace SASDProject.Web.Infrastructure;

/// <summary>
/// จัดการ Error จาก API แบบรวมศูนย์สำหรับทุก MVC Controller
/// - 401: Token หมดอายุ/ไม่ถูกต้อง → ออกจากระบบแล้วพาไปหน้าเข้าสู่ระบบ
/// - 403: ไม่มีสิทธิ์ → แจ้งเตือนแล้วกลับหน้าเดิม
/// - 404: ไม่พบข้อมูล → หน้า NotFound
/// - เชื่อมต่อ API ไม่ได้ → หน้า Error พร้อมคำอธิบาย
/// </summary>
public class ApiExceptionFilter : IAsyncExceptionFilter
{
    private readonly ITempDataDictionaryFactory _tempDataFactory;
    private readonly IModelMetadataProvider _metadataProvider;

    public ApiExceptionFilter(ITempDataDictionaryFactory tempDataFactory, IModelMetadataProvider metadataProvider)
    {
        _tempDataFactory = tempDataFactory;
        _metadataProvider = metadataProvider;
    }

    public async Task OnExceptionAsync(ExceptionContext context)
    {
        var httpContext = context.HttpContext;

        if (context.Exception is ApiException api)
        {
            switch (api.StatusCode)
            {
                case HttpStatusCode.Unauthorized:
                    await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    SetFlash(httpContext, "warning", "เซสชันหมดอายุ กรุณาเข้าสู่ระบบอีกครั้ง");
                    context.Result = new RedirectToActionResult("Login", "Account",
                        new { returnUrl = ReturnUrlFor(httpContext.Request) });
                    break;

                case HttpStatusCode.Forbidden:
                    SetFlash(httpContext, "danger", api.Message);
                    var referer = httpContext.Request.Headers.Referer.ToString();
                    context.Result = new RedirectResult(string.IsNullOrEmpty(referer) ? "/" : referer);
                    break;

                case HttpStatusCode.NotFound:
                    context.Result = ErrorView("NotFound", api.Message, StatusCodes.Status404NotFound);
                    break;

                default:
                    context.Result = ErrorView("Error", api.Message, (int)api.StatusCode);
                    break;
            }

            context.ExceptionHandled = true;
        }
        else if (context.Exception is HttpRequestException or TaskCanceledException)
        {
            context.Result = ErrorView("Error",
                "ไม่สามารถเชื่อมต่อกับ Web API ได้ กรุณาตรวจสอบว่าโปรเจกต์ SASDProject.Api กำลังรันอยู่ และตั้งค่า ApiSettings:BaseUrl ถูกต้อง",
                StatusCodes.Status503ServiceUnavailable);
            context.ExceptionHandled = true;
        }
    }

    /// <summary>
    /// หน้าที่จะกลับไปหลังล็อกอินใหม่: ถ้าเป็น GET ใช้ URL เดิม
    /// ถ้าเป็น POST (เช่น ส่งความเห็น) ใช้หน้าที่ผู้ใช้อยู่ก่อนกดส่ง (Referer) เพราะ URL ของ POST เปิดด้วย GET ไม่ได้
    /// </summary>
    private static string ReturnUrlFor(HttpRequest request)
    {
        if (HttpMethods.IsGet(request.Method))
        {
            return request.Path + request.QueryString;
        }

        return Uri.TryCreate(request.Headers.Referer.ToString(), UriKind.Absolute, out var referer)
            ? referer.PathAndQuery
            : "/";
    }

    private void SetFlash(HttpContext httpContext, string type, string message)
    {
        var tempData = _tempDataFactory.GetTempData(httpContext);
        tempData["FlashType"] = type;
        tempData["FlashMessage"] = message;
        // ผลลัพธ์จาก Exception Filter ไม่ผ่าน Filter ที่บันทึก TempData อัตโนมัติ จึงต้องสั่งบันทึกเอง
        tempData.Save();
    }

    private ViewResult ErrorView(string viewName, string message, int statusCode) => new()
    {
        ViewName = viewName,
        StatusCode = statusCode,
        ViewData = new ViewDataDictionary(_metadataProvider, new ModelStateDictionary())
        {
            ["ErrorMessage"] = message
        }
    };
}
