using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SASDProject.Web.Models;
using SASDProject.Web.Services;

namespace SASDProject.Web.Controllers;

/// <summary>หน้าอ่าน / ตั้ง / แก้ไข / ลบกระทู้ (ทุกการทำงานเรียกผ่าน REST API)</summary>
[Route("topics")]
public class TopicsController : BaseController
{
    // แปลงชื่อ Field ของ API (Tags) ให้ตรงกับช่องในฟอร์ม (TagsText)
    private static readonly Dictionary<string, string> FieldMap = new() { ["Tags"] = nameof(TopicFormViewModel.TagsText) };

    private readonly IWebboardApiClient _api;

    public TopicsController(IWebboardApiClient api)
    {
        _api = api;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var topic = await _api.GetTopicAsync(id);
        ViewData["Title"] = topic.Title;
        return View(new TopicDetailsViewModel { Topic = topic });
    }

    [Authorize]
    [HttpGet("create")]
    public async Task<IActionResult> Create(int? roomId)
    {
        var model = new TopicFormViewModel { Rooms = await _api.GetRoomsAsync(), RoomId = roomId ?? 0 };
        return View(model);
    }

    [Authorize]
    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TopicFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Rooms = await _api.GetRoomsAsync();
            return View(model);
        }

        try
        {
            var created = await _api.CreateTopicAsync(model.ToRequest());
            Flash("success", "ตั้งกระทู้เรียบร้อยแล้ว");
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            AddApiErrors(ModelState, ex, FieldMap);
            model.Rooms = await _api.GetRoomsAsync();
            return View(model);
        }
    }

    [Authorize]
    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var topic = await _api.GetTopicAsync(id, incrementView: false);

        var model = new TopicFormViewModel
        {
            Id = topic.Id,
            Title = topic.Title,
            Content = topic.Content,
            RoomId = topic.RoomId,
            TagsText = string.Join(", ", topic.Tags.Select(t => "#" + t)),
            Rooms = await _api.GetRoomsAsync()
        };
        return View(model);
    }

    [Authorize]
    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TopicFormViewModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid)
        {
            model.Rooms = await _api.GetRoomsAsync();
            return View(model);
        }

        try
        {
            await _api.UpdateTopicAsync(id, model.ToRequest());
            Flash("success", "แก้ไขกระทู้เรียบร้อยแล้ว");
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            AddApiErrors(ModelState, ex, FieldMap);
            model.Rooms = await _api.GetRoomsAsync();
            return View(model);
        }
    }

    [Authorize]
    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _api.DeleteTopicAsync(id);
        Flash("success", "ลบกระทู้เรียบร้อยแล้ว");
        return Redirect("/");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/pin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePin(int id)
    {
        var pinned = await _api.TogglePinAsync(id);
        Flash("info", pinned ? "ปักหมุดกระทู้แล้ว" : "ยกเลิกปักหมุดกระทู้แล้ว");
        return RedirectToAction(nameof(Details), new { id });
    }
}
