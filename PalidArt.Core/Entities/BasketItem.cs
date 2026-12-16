using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;

public class BasketItem : AuditableEntity
{
    public Guid BasketId { get; set; }
    public Basket Basket { get; set; } = null!;

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }
    public string? AdditionalNotes { get; set; }
}
