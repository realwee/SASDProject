using SASDProject.Api.Exceptions;
using SASDProject.DataAccess.Entities;
using SASDProject.DataAccess.Repositories;
using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Services;

/// <summary>
/// Business Logic ของความเห็น รวมถึงการตอบกลับความเห็น (Nested Comment)
/// </summary>
public class CommentService : ICommentService
{
    private readonly ICommentRepository _comments;
    private readonly ITopicRepository _topics;

    public CommentService(ICommentRepository comments, ITopicRepository topics)
    {
        _comments = comments;
        _topics = topics;
    }

    public async Task<List<CommentDto>> GetByTopicAsync(int topicId)
    {
        var topic = await _topics.GetDetailAsync(topicId)
                    ?? throw new NotFoundException("ไม่พบกระทู้");
        return TopicService.BuildCommentTree(topic.Comments);
    }

    public async Task<CommentDto> CreateAsync(int topicId, CreateCommentRequest request, int currentUserId)
    {
        if (!await _topics.ExistsAsync(topicId))
        {
            throw new NotFoundException("ไม่พบกระทู้ที่ต้องการแสดงความเห็น");
        }

        // ถ้าเป็นการตอบกลับ ต้องตรวจว่าความเห็นแม่มีอยู่จริงและอยู่ในกระทู้เดียวกัน
        if (request.ParentCommentId is int parentId)
        {
            var parent = await _comments.GetByIdAsync(parentId);
            if (parent is null || parent.TopicId != topicId)
            {
                throw new BadRequestException("ไม่พบความเห็นที่ต้องการตอบกลับในกระทู้นี้");
            }
        }

        var comment = new Comment
        {
            TopicId = topicId,
            AuthorId = currentUserId,
            ParentCommentId = request.ParentCommentId,
            Content = request.Content.Trim()
        };

        await _comments.AddAsync(comment);
        await _comments.SaveChangesAsync();

        var saved = await _comments.GetWithAuthorAsync(comment.Id);
        return saved!.ToDto();
    }

    public async Task<CommentDto> UpdateAsync(int id, UpdateCommentRequest request, int currentUserId, bool isAdmin)
    {
        var comment = await _comments.GetByIdAsync(id)
                      ?? throw new NotFoundException("ไม่พบความเห็นที่ต้องการแก้ไข");

        TopicService.EnsureCanModify(comment.AuthorId, currentUserId, isAdmin, "แก้ไขความเห็น");

        comment.Content = request.Content.Trim();
        await _comments.SaveChangesAsync();

        var saved = await _comments.GetWithAuthorAsync(comment.Id);
        return saved!.ToDto();
    }

    /// <returns>รหัสกระทู้ของความเห็นที่ถูกลบ (ให้หน้าเว็บ Redirect กลับไปได้)</returns>
    public async Task<int> DeleteAsync(int id, int currentUserId, bool isAdmin)
    {
        var comment = await _comments.GetByIdAsync(id)
                      ?? throw new NotFoundException("ไม่พบความเห็นที่ต้องการลบ");

        TopicService.EnsureCanModify(comment.AuthorId, currentUserId, isAdmin, "ลบความเห็น");

        var topicId = comment.TopicId;
        _comments.Remove(comment); // ความเห็นย่อยทั้งหมดใต้ความเห็นนี้ถูกลบตาม (CASCADE)
        await _comments.SaveChangesAsync();
        return topicId;
    }
}
