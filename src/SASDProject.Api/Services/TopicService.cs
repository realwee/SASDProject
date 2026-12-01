using SASDProject.Api.Exceptions;
using SASDProject.DataAccess.Entities;
using SASDProject.DataAccess.Models;
using SASDProject.DataAccess.Repositories;
using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Services;

/// <summary>
/// Business Logic ของกระทู้:
/// - ค้นหา/กรองตามห้อง แท็ก คำค้น พร้อมแบ่งหน้า
/// - สร้าง/แก้ไข/ลบ โดยแก้ไข/ลบได้เฉพาะเจ้าของกระทู้หรือ Admin
/// - ประกอบความเห็นแบบแบนให้เป็นต้นไม้ (Nested Comment)
/// </summary>
public class TopicService : ITopicService
{
    private const int MaxTagsPerTopic = 5;
    private const int MaxPageSize = 50;

    private readonly ITopicRepository _topics;
    private readonly IRoomRepository _rooms;
    private readonly ITagRepository _tags;

    public TopicService(ITopicRepository topics, IRoomRepository rooms, ITagRepository tags)
    {
        _topics = topics;
        _rooms = rooms;
        _tags = tags;
    }

    public async Task<PagedResult<TopicSummaryDto>> SearchAsync(TopicQuery query)
    {
        // ป้องกันค่าหน้า/ขนาดหน้าที่ผิดปกติ
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);

        var filter = new TopicFilter
        {
            RoomSlug = query.Room?.Trim().ToLowerInvariant(),
            TagName = TagService.Normalize(new[] { query.Tag ?? string.Empty }).FirstOrDefault(),
            Search = query.Search,
            AuthorId = query.AuthorId,
            Skip = (page - 1) * pageSize,
            Take = pageSize
        };

        var (items, total) = await _topics.SearchAsync(filter);

        return new PagedResult<TopicSummaryDto>
        {
            Items = items.Select(x => x.Topic.ToSummaryDto(x.CommentCount)).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<TopicDetailDto> GetDetailAsync(int id, bool incrementView)
    {
        if (incrementView)
        {
            await _topics.IncrementViewCountAsync(id);
        }

        var topic = await _topics.GetDetailAsync(id)
                    ?? throw new NotFoundException("ไม่พบกระทู้ที่ต้องการ (อาจถูกลบไปแล้ว)");

        var dto = new TopicDetailDto { Content = topic.Content };
        Mapper.FillSummary(dto, topic, topic.Comments.Count);
        dto.Comments = BuildCommentTree(topic.Comments);
        return dto;
    }

    public async Task<TopicDetailDto> CreateAsync(TopicUpsertRequest request, int currentUserId)
    {
        await EnsureRoomExistsAsync(request.RoomId);

        var topic = new Topic
        {
            Title = request.Title.Trim(),
            Content = request.Content.Trim(),
            RoomId = request.RoomId,
            AuthorId = currentUserId
        };

        await ApplyTagsAsync(topic, request.Tags);

        await _topics.AddAsync(topic);
        await _topics.SaveChangesAsync();

        return await GetDetailAsync(topic.Id, incrementView: false);
    }

    public async Task<TopicDetailDto> UpdateAsync(int id, TopicUpsertRequest request, int currentUserId, bool isAdmin)
    {
        var topic = await _topics.GetForUpdateAsync(id)
                    ?? throw new NotFoundException("ไม่พบกระทู้ที่ต้องการแก้ไข");

        EnsureCanModify(topic.AuthorId, currentUserId, isAdmin, "แก้ไขกระทู้");
        await EnsureRoomExistsAsync(request.RoomId);

        topic.Title = request.Title.Trim();
        topic.Content = request.Content.Trim();
        topic.RoomId = request.RoomId;

        await ApplyTagsAsync(topic, request.Tags);
        await _topics.SaveChangesAsync();

        return await GetDetailAsync(topic.Id, incrementView: false);
    }

    public async Task DeleteAsync(int id, int currentUserId, bool isAdmin)
    {
        var topic = await _topics.GetForUpdateAsync(id)
                    ?? throw new NotFoundException("ไม่พบกระทู้ที่ต้องการลบ");

        EnsureCanModify(topic.AuthorId, currentUserId, isAdmin, "ลบกระทู้");

        // ความเห็นและการติดแท็กของกระทู้จะถูกลบตามโดยฐานข้อมูล (ON DELETE CASCADE)
        _topics.Remove(topic);
        await _topics.SaveChangesAsync();
    }

    public async Task<bool> TogglePinAsync(int id)
    {
        var topic = await _topics.GetForUpdateAsync(id)
                    ?? throw new NotFoundException("ไม่พบกระทู้");

        topic.IsPinned = !topic.IsPinned;
        await _topics.SaveChangesAsync();
        return topic.IsPinned;
    }

    // ===================== Helper Methods =====================

    /// <summary>ตรวจสิทธิ์: ต้องเป็นเจ้าของ หรือเป็น Admin</summary>
    internal static void EnsureCanModify(int ownerId, int currentUserId, bool isAdmin, string action)
    {
        if (ownerId != currentUserId && !isAdmin)
        {
            throw new ForbiddenException($"คุณไม่มีสิทธิ์{action}นี้ (ทำได้เฉพาะเจ้าของหรือผู้ดูแลระบบ)");
        }
    }

    private async Task EnsureRoomExistsAsync(int roomId)
    {
        if (!await _rooms.ExistsAsync(roomId))
        {
            throw new BadRequestException("ไม่พบห้องที่เลือก");
        }
    }

    /// <summary>
    /// อัปเดตแท็กของกระทู้แบบเปรียบเทียบส่วนต่าง (Diff):
    /// ลบเฉพาะแท็กที่ถูกเอาออก และเพิ่มเฉพาะแท็กใหม่ แท็กเดิมที่ยังอยู่ไม่ถูกแตะต้อง
    /// </summary>
    private async Task ApplyTagsAsync(Topic topic, IEnumerable<string>? rawTags)
    {
        var names = TagService.Normalize(rawTags);
        if (names.Count > MaxTagsPerTopic)
        {
            throw new BadRequestException($"ติดแท็กได้สูงสุด {MaxTagsPerTopic} แท็ก");
        }

        var tags = await _tags.GetOrCreateAsync(names);
        var wantedTagIds = tags.Where(t => t.Id != 0).Select(t => t.Id).ToHashSet();

        // 1) ลบแท็กที่ไม่ต้องการแล้ว
        foreach (var existing in topic.TopicTags.Where(tt => !wantedTagIds.Contains(tt.TagId)).ToList())
        {
            topic.TopicTags.Remove(existing);
        }

        // 2) เพิ่มแท็กที่ยังไม่มี (รวมถึงแท็กที่เพิ่งสร้างใหม่ซึ่งยังไม่มี Id)
        foreach (var tag in tags)
        {
            var alreadyLinked = tag.Id != 0 && topic.TopicTags.Any(tt => tt.TagId == tag.Id);
            if (!alreadyLinked)
            {
                topic.TopicTags.Add(new TopicTag { Topic = topic, Tag = tag });
            }
        }
    }

    /// <summary>
    /// ประกอบรายการความเห็นแบบแบน (flat list) ให้เป็นต้นไม้ (tree) ในหน่วยความจำ
    /// ใช้ Dictionary ทำให้ทำงานแบบ O(n) ไม่ต้อง Query ฐานข้อมูลซ้อนทีละชั้น
    /// </summary>
    internal static List<CommentDto> BuildCommentTree(IEnumerable<Comment> comments)
    {
        var dtos = comments
            .OrderBy(c => c.CreatedAt)
            .Select(c => c.ToDto())
            .ToList();

        var lookup = dtos.ToDictionary(c => c.Id);
        var roots = new List<CommentDto>();

        foreach (var dto in dtos)
        {
            if (dto.ParentCommentId is int parentId && lookup.TryGetValue(parentId, out var parent))
            {
                parent.Replies.Add(dto);
            }
            else
            {
                roots.Add(dto);
            }
        }

        return roots;
    }
}
