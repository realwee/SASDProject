using Microsoft.AspNetCore.Mvc;
using SASDProject.Api.Services;
using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Controllers;

/// <summary>REST API ของแท็ก</summary>
[ApiController]
[Route("api/tags")]
public class TagsController : ControllerBase
{
    private readonly ITagService _tags;

    public TagsController(ITagService tags)
    {
        _tags = tags;
    }

    /// <summary>รายชื่อแท็กทั้งหมด เรียงตามความนิยม (จำนวนกระทู้)</summary>
    [HttpGet]
    public async Task<ActionResult<List<TagDto>>> GetAll() => Ok(await _tags.GetAllAsync());
}
