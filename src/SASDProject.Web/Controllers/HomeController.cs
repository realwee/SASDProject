using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SASDProject.Shared.Dtos;
using SASDProject.Web.Models;
using SASDProject.Web.Services;

namespace SASDProject.Web.Controllers;

/// <summary>หน้ารายการกระทู้: หน้าแรก, กรองตามห้อง, กรองตามแท็ก และค้นหา</summary>
public class HomeController : BaseController
{
    private const int PageSize = 10;
    private readonly IWebboardApiClient _api;

    public HomeController(IWebboardApiClient api)
    {
        _api = api;
    }

    [HttpGet("/")]
    [HttpGet("/rooms/{room}")]
    [HttpGet("/tags/{tag}")]
    public async Task<IActionResult> Index(string? room, string? tag, string? search, int page = 1)
    {
        var model = new TopicListViewModel
        {
            Tag = tag,
            Search = search,
            Topics = await _api.GetTopicsAsync(new TopicQuery
            {
                Room = room,
                Tag = tag,
                Search = search,
                Page = page,
                PageSize = PageSize
            })
        };

        if (!string.IsNullOrEmpty(room))
        {
            model.Room = await _api.GetRoomAsync(room);
        }

        return View(model);
    }

    [HttpGet("/about")]
    public IActionResult About() => View();

    [HttpGet("/error")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ViewData["ErrorMessage"] = "เกิดข้อผิดพลาดที่ไม่คาดคิด กรุณาลองใหม่อีกครั้ง";
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpGet("/not-found")]
    public IActionResult PageNotFound()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("NotFound");
    }
}
