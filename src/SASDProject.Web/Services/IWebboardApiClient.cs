using SASDProject.Shared.Dtos;

namespace SASDProject.Web.Services;

/// <summary>
/// ตัวกลางที่ชั้น Presentation (MVC) ใช้เรียก REST API ของชั้น Domain
/// MVC Controller ทุกตัวคุยกับข้อมูลผ่าน Interface นี้เท่านั้น ไม่มีการต่อฐานข้อมูลตรง
/// </summary>
public interface IWebboardApiClient
{
    // ---------- Auth ----------
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);

    // ---------- Rooms / Tags ----------
    Task<List<RoomDto>> GetRoomsAsync();
    Task<RoomDto> GetRoomAsync(string slug);
    Task<List<TagDto>> GetTagsAsync();

    // ---------- Topics ----------
    Task<PagedResult<TopicSummaryDto>> GetTopicsAsync(TopicQuery query);
    Task<TopicDetailDto> GetTopicAsync(int id, bool incrementView = true);
    Task<TopicDetailDto> CreateTopicAsync(TopicUpsertRequest request);
    Task<TopicDetailDto> UpdateTopicAsync(int id, TopicUpsertRequest request);
    Task DeleteTopicAsync(int id);
    Task<bool> TogglePinAsync(int id);

    // ---------- Comments ----------
    Task<CommentDto> CreateCommentAsync(int topicId, CreateCommentRequest request);
    Task<CommentDto> UpdateCommentAsync(int commentId, UpdateCommentRequest request);
    Task DeleteCommentAsync(int commentId);
}
