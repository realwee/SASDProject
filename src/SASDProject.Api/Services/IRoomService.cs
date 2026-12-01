using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Services;

public interface IRoomService
{
    Task<List<RoomDto>> GetAllAsync();
    Task<RoomDto> GetBySlugAsync(string slug);
}
