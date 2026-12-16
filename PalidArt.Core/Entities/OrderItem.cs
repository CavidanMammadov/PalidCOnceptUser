using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;

public class OrderItem :AuditableEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public string? AdditionalNotes { get; set; }
    public Decimal UnitPrice { get; set; }
}

