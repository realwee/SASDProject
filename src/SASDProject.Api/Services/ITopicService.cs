using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Services;

public interface ITopicService
{
    Task<PagedResult<TopicSummaryDto>> SearchAsync(TopicQuery query);
    Task<TopicDetailDto> GetDetailAsync(int id, bool incrementView);
    Task<TopicDetailDto> CreateAsync(TopicUpsertRequest request, int currentUserId);
    Task<TopicDetailDto> UpdateAsync(int id, TopicUpsertRequest request, int currentUserId, bool isAdmin);
    Task DeleteAsync(int id, int currentUserId, bool isAdmin);
    Task<bool> TogglePinAsync(int id);
}
