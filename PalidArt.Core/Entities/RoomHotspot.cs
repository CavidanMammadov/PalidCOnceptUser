using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;

public class RoomHotspot : AuditableEntity
{
    public Guid RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string Label { get; set; } = string.Empty;
    public decimal X { get; set; }
    public decimal Y { get; set; }
    public string? Description { get; set; }
}
