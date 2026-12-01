using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SASDProject.Api.Infrastructure;
using SASDProject.Api.Services;
using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Controllers;

/// <summary>REST API ของกระทู้ (CRUD + ค้นหา/กรอง)</summary>
[ApiController]
[Route("api/topics")]
public class TopicsController : ControllerBase
{
    private readonly ITopicService _topics;

    public TopicsController(ITopicService topics)
    {
        _topics = topics;
    }

    /// <summary>
    /// ค้นหา/กรองกระทู้ เช่น
    /// GET /api/topics?room=technology&amp;tag=คำถาม&amp;search=dotnet&amp;page=1&amp;pageSize=10
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<TopicSummaryDto>>> Search([FromQuery] TopicQuery query) =>
        Ok(await _topics.SearchAsync(query));

    /// <summary>อ่านกระทู้พร้อมความเห็นทั้งหมด (incrementView=false ถ้าไม่ต้องการนับยอดวิว เช่น หน้าแก้ไข)</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TopicDetailDto>> GetById(int id, [FromQuery] bool incrementView = true) =>
        Ok(await _topics.GetDetailAsync(id, incrementView));

    /// <summary>ตั้งกระทู้ใหม่ (ต้องล็อกอิน)</summary>
    [Authorize]
    [HttpPost]
    [ProducesResponseType<TopicDetailDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<TopicDetailDto>> Create(TopicUpsertRequest request)
    {
        var created = await _topics.CreateAsync(request, User.GetUserId());
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>แก้ไขกระทู้ (เจ้าของหรือ Admin)</summary>
    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TopicDetailDto>> Update(int id, TopicUpsertRequest request) =>
        Ok(await _topics.UpdateAsync(id, request, User.GetUserId(), User.IsAdmin()));

    /// <summary>ลบกระทู้ (เจ้าของหรือ Admin)</summary>
    [Authorize]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await _topics.DeleteAsync(id, User.GetUserId(), User.IsAdmin());
        return NoContent();
    }

    /// <summary>ปักหมุด / ยกเลิกปักหมุดกระทู้ (เฉพาะ Admin)</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}/pin")]
    public async Task<ActionResult<object>> TogglePin(int id) =>
        Ok(new { isPinned = await _topics.TogglePinAsync(id) });
}
