using PalidArt.BL.DTOs.Room;

namespace PalidArt.BL.Services.Abstracts.Internal;

public interface IRoomService
{
    Task<List<RoomGetAllDto>> GetAllAsync();
    Task<RoomGetByIdDto?> GetByIdAsync(Guid id);
}
