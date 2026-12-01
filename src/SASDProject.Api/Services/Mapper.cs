using SASDProject.DataAccess.Entities;
using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Services;

/// <summary>
/// แปลง Entity (ชั้น Data Access) เป็น DTO (ส่งออกทาง API)
/// แยกไว้ที่เดียวเพื่อไม่ให้ Entity หลุดออกไปนอกชั้น Domain (เช่น PasswordHash)
/// </summary>
public static class Mapper
{
    public static UserDto ToDto(this User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        DisplayName = user.DisplayName,
        Role = user.Role.ToString(),
        CreatedAt = user.CreatedAt
    };

    public static RoomDto ToDto(this Room room, int topicCount) => new()
    {
        Id = room.Id,
        Name = room.Name,
        Slug = room.Slug,
        Description = room.Description,
        Icon = room.Icon,
        TopicCount = topicCount
    };

    public static TopicSummaryDto ToSummaryDto(this Topic topic, int commentCount)
    {
        var dto = new TopicSummaryDto();
        FillSummary(dto, topic, commentCount);
        return dto;
    }

    public static CommentDto ToDto(this Comment comment) => new()
    {
        Id = comment.Id,
        TopicId = comment.TopicId,
        ParentCommentId = comment.ParentCommentId,
        Content = comment.Content,
        AuthorId = comment.AuthorId,
        AuthorName = comment.Author?.DisplayName ?? string.Empty,
        CreatedAt = comment.CreatedAt,
        UpdatedAt = comment.UpdatedAt
    };

    /// <summary>ใส่ข้อมูลส่วนสรุปของกระทู้ (ใช้ร่วมกันทั้ง Summary และ Detail)</summary>
    public static void FillSummary(TopicSummaryDto dto, Topic topic, int commentCount)
    {
        dto.Id = topic.Id;
        dto.Title = topic.Title;
        dto.Excerpt = MakeExcerpt(topic.Content);
        dto.RoomId = topic.RoomId;
        dto.RoomName = topic.Room?.Name ?? string.Empty;
        dto.RoomSlug = topic.Room?.Slug ?? string.Empty;
        dto.AuthorId = topic.AuthorId;
        dto.AuthorName = topic.Author?.DisplayName ?? string.Empty;
        dto.CreatedAt = topic.CreatedAt;
        dto.UpdatedAt = topic.UpdatedAt;
        dto.ViewCount = topic.ViewCount;
        dto.CommentCount = commentCount;
        dto.IsPinned = topic.IsPinned;
        dto.Tags = topic.TopicTags
            .Where(tt => tt.Tag != null)
            .Select(tt => tt.Tag.Name)
            .OrderBy(n => n)
            .ToList();
    }

    private static string MakeExcerpt(string content)
    {
        var singleLine = content.Replace("\r", " ").Replace("\n", " ").Trim();
        return singleLine.Length <= 200 ? singleLine : singleLine[..200].TrimEnd() + "…";
    }
}
