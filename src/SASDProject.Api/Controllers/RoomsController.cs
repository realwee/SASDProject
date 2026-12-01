using Microsoft.AspNetCore.Mvc;
using SASDProject.Api.Services;
using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Controllers;

/// <summary>REST API ของห้อง / หมวดหมู่</summary>
[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _rooms;

    public RoomsController(IRoomService rooms)
    {
        _rooms = rooms;
    }

    /// <summary>รายชื่อห้องทั้งหมด พร้อมจำนวนกระทู้</summary>
    [HttpGet]
    public async Task<ActionResult<List<RoomDto>>> GetAll() => Ok(await _rooms.GetAllAsync());

    /// <summary>ข้อมูลห้องตาม slug เช่น /api/rooms/technology</summary>
    [HttpGet("{slug}")]
    public async Task<ActionResult<RoomDto>> GetBySlug(string slug) => Ok(await _rooms.GetBySlugAsync(slug));
}
