using Microsoft.AspNetCore.Mvc;
using SASDProject.Web.Models;
using SASDProject.Web.Services;

namespace SASDProject.Web.ViewComponents;

/// <summary>
/// แถบด้านข้าง: รายชื่อห้อง + แท็กยอดนิยม (ดึงจาก API ทุกครั้งที่แสดงหน้า)
/// ถ้าเรียก API ไม่สำเร็จจะแสดง Sidebar ว่าง แทนที่จะทำให้ทั้งหน้า Error
/// </summary>
public class SidebarViewComponent : ViewComponent
{
    private readonly IWebboardApiClient _api;
    private readonly ILogger<SidebarViewComponent> _logger;

    public SidebarViewComponent(IWebboardApiClient api, ILogger<SidebarViewComponent> logger)
    {
        _api = api;
        _logger = logger;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = new SidebarViewModel
        {
            CurrentRoom = RouteData.Values["room"] as string,
            CurrentTag = RouteData.Values["tag"] as string
        };

        try
        {
            var roomsTask = _api.GetRoomsAsync();
            var tagsTask = _api.GetTagsAsync();
            await Task.WhenAll(roomsTask, tagsTask);
            model.Rooms = roomsTask.Result;
            model.Tags = tagsTask.Result.Where(t => t.TopicCount > 0).Take(20).ToList();
        }
        catch (Exception ex) when (ex is HttpRequestException or ApiException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "โหลดข้อมูล Sidebar ไม่สำเร็จ");
        }

        return View(model);
    }
}
