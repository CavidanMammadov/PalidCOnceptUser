using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;

public class Notification : BaseEntity
{
    public string Type { get; set; } = "NewOrder";
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Guid? OrderId { get; set; }
    public bool EmailSent { get; set; }
    public string? Error { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}
