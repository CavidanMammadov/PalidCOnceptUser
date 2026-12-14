using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;

public class Basket : AuditableEntity
{
    public string? UserId { get; set; }
    public string? GuestId { get; set; }

    public ICollection<BasketItem> Items { get; set; } = new List<BasketItem>();
}