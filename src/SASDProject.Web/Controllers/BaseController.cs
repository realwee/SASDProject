using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SASDProject.Web.Services;

namespace SASDProject.Web.Controllers;

/// <summary>Controller แม่ที่มีเมธอดช่วยร่วมกัน (ข้อความแจ้งเตือน, แปลง Error จาก API ลง ModelState)</summary>
public abstract class BaseController : Controller
{
    /// <summary>แสดงข้อความแจ้งเตือนครั้งเดียวที่ด้านบนของหน้าถัดไป (type: success, danger, warning, info)</summary>
    protected void Flash(string type, string message)
    {
        TempData["FlashType"] = type;
        TempData["FlashMessage"] = message;
    }

    /// <summary>นำ Validation Error จาก API มาแสดงที่ช่องกรอกที่ตรงกันในฟอร์ม</summary>
    protected static void AddApiErrors(ModelStateDictionary modelState, ApiException ex, IDictionary<string, string>? fieldMap = null)
    {
        if (ex.Errors.Count == 0)
        {
            modelState.AddModelError(string.Empty, ex.Message);
            return;
        }

        foreach (var (field, messages) in ex.Errors)
        {
            var key = fieldMap != null && fieldMap.TryGetValue(field, out var mapped) ? mapped : field;
            foreach (var message in messages)
            {
                modelState.AddModelError(key, message);
            }
        }
    }
}
