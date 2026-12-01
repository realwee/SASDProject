using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SASDProject.Shared.Dtos;
using SASDProject.Web.Services;

namespace SASDProject.Web.Controllers;

/// <summary>รับฟอร์มเขียน / ตอบกลับ / แก้ไข / ลบความเห็น แล้วส่งต่อไปยัง REST API</summary>
[Authorize]
[Route("comments")]
public class CommentsController : BaseController
{
    private readonly IWebboardApiClient _api;

    public CommentsController(IWebboardApiClient api)
    {
        _api = api;
    }

    /// <summary>เขียนความเห็นใหม่ (ถ้ามี parentCommentId = ตอบกลับความเห็นนั้น)</summary>
    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int topicId, int? parentCommentId, string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            Flash("warning", "กรุณาพิมพ์ความเห็นก่อนส่ง");
            return RedirectToTopic(topicId, parentCommentId);
        }

        try
        {
            var created = await _api.CreateCommentAsync(topicId, new CreateCommentRequest
            {
                Content = content,
                ParentCommentId = parentCommentId
            });
            Flash("success", parentCommentId.HasValue ? "ตอบกลับความเห็นแล้ว" : "แสดงความเห็นแล้ว");
            return RedirectToTopic(topicId, created.Id);
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            Flash("danger", ex.Message);
            return RedirectToTopic(topicId, parentCommentId);
        }
    }

    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, int topicId, string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            Flash("warning", "ความเห็นต้องไม่ว่างเปล่า");
            return RedirectToTopic(topicId, id);
        }

        await _api.UpdateCommentAsync(id, new UpdateCommentRequest { Content = content });
        Flash("success", "แก้ไขความเห็นแล้ว");
        return RedirectToTopic(topicId, id);
    }

    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int topicId)
    {
        await _api.DeleteCommentAsync(id);
        Flash("success", "ลบความเห็นแล้ว");
        return RedirectToTopic(topicId, null);
    }

    /// <summary>กลับไปหน้ากระทู้ และเลื่อนไปยังความเห็นที่เกี่ยวข้อง (#comment-{id})</summary>
    private IActionResult RedirectToTopic(int topicId, int? commentId)
    {
        var url = Url.Action("Details", "Topics", new { id = topicId }) ?? "/";
        return Redirect(commentId.HasValue ? $"{url}#comment-{commentId}" : $"{url}#comments");
    }
}
