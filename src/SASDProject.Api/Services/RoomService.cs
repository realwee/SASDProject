using SASDProject.Api.Exceptions;
using SASDProject.DataAccess.Repositories;
using SASDProject.Shared.Dtos;

namespace SASDProject.Api.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _rooms;

    public RoomService(IRoomRepository rooms)
    {
        _rooms = rooms;
    }

    public async Task<List<RoomDto>> GetAllAsync()
    {
        var rooms = await _rooms.GetAllWithTopicCountAsync();
        return rooms.Select(r => r.Room.ToDto(r.TopicCount)).ToList();
    }

    public async Task<RoomDto> GetBySlugAsync(string slug)
    {
        var room = await _rooms.GetBySlugAsync(slug.ToLowerInvariant())
                   ?? throw new NotFoundException("ไม่พบห้องที่ต้องการ");
        return room.Room.ToDto(room.TopicCount);
    }
}
