using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Services;

public interface ICommentService
{
    Task<List<CommentDto>> GetByTopicAsync(int topicId);
    Task<CommentDto> CreateAsync(int topicId, CreateCommentRequest request, int currentUserId);
    Task<CommentDto> UpdateAsync(int id, UpdateCommentRequest request, int currentUserId, bool isAdmin);
    Task<int> DeleteAsync(int id, int currentUserId, bool isAdmin);
}
