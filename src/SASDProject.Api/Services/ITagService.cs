using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Services;

public interface ITagService
{
    Task<List<TagDto>> GetAllAsync();
}
