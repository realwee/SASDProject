using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SASDProject.Api.Infrastructure;
using SASDProject.Api.Services;
using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Controllers;

/// <summary>REST API ของความเห็น (รองรับ Nested Comment ผ่าน ParentCommentId)</summary>
[ApiController]
[Route("api")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _comments;

    public CommentsController(ICommentService comments)
    {
        _comments = comments;
    }

    /// <summary>ความเห็นทั้งหมดของกระทู้ในรูปแบบต้นไม้</summary>
    [HttpGet("topics/{topicId:int}/comments")]
    public async Task<ActionResult<List<CommentDto>>> GetByTopic(int topicId) =>
        Ok(await _comments.GetByTopicAsync(topicId));

    /// <summary>
    /// เขียนความเห็นใต้กระทู้ ถ้าส่ง parentCommentId มาด้วย = ตอบกลับความเห็นนั้น (ต้องล็อกอิน)
    /// </summary>
    [Authorize]
    [HttpPost("topics/{topicId:int}/comments")]
    [ProducesResponseType<CommentDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<CommentDto>> Create(int topicId, CreateCommentRequest request)
    {
        var created = await _comments.CreateAsync(topicId, request, User.GetUserId());
        return Created($"/api/comments/{created.Id}", created);
    }

    /// <summary>แก้ไขความเห็น (เจ้าของหรือ Admin)</summary>
    [Authorize]
    [HttpPut("comments/{id:int}")]
    public async Task<ActionResult<CommentDto>> Update(int id, UpdateCommentRequest request) =>
        Ok(await _comments.UpdateAsync(id, request, User.GetUserId(), User.IsAdmin()));

    /// <summary>ลบความเห็น และความเห็นย่อยทั้งหมดที่อยู่ใต้มัน (เจ้าของหรือ Admin)</summary>
    [Authorize]
    [HttpDelete("comments/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await _comments.DeleteAsync(id, User.GetUserId(), User.IsAdmin());
        return NoContent();
    }
}
