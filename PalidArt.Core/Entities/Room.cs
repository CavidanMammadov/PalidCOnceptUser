using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;

public class Room : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }

    public ICollection<RoomImage> Images { get; set; } = [];
    public ICollection<RoomHotspot> Hotspots { get; set; } = [];
}
