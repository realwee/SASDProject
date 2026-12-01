using SASDProject.DataAccess.Repositories;
using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Services;

public class TagService : ITagService
{
    private readonly ITagRepository _tags;

    public TagService(ITagRepository tags)
    {
        _tags = tags;
    }

    public async Task<List<TagDto>> GetAllAsync()
    {
        var tags = await _tags.GetAllWithTopicCountAsync();
        return tags
            .Select(t => new TagDto { Id = t.Tag.Id, Name = t.Tag.Name, TopicCount = t.TopicCount })
            .ToList();
    }

    /// <summary>
    /// ทำความสะอาดชื่อแท็ก: ตัดช่องว่าง, ตัด # นำหน้า, แปลงอังกฤษเป็นตัวเล็ก, ตัดชื่อซ้ำ, จำกัดความยาว 50 ตัวอักษร
    /// ตัวอย่าง: [" #คำถาม", "DotNet", "#dotnet", ""] → ["คำถาม", "dotnet"]
    /// </summary>
    public static List<string> Normalize(IEnumerable<string>? rawTags) =>
        (rawTags ?? Enumerable.Empty<string>())
            .Select(t => t.Trim().TrimStart('#').Trim().ToLowerInvariant().Replace(' ', '-'))
            .Where(t => t.Length > 0)
            .Select(t => t.Length > 50 ? t[..50] : t)
            .Distinct()
            .ToList();
}
