using PalidArt.Core.Entities.Common;
using PalidArt.Core.Enums;

namespace PalidArt.Core.Entities;

public class Order : AuditableEntity
{
    public string? UserId { get; set; }
    public string? GuestId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string? CustomerNotes { get; set; }

    public decimal TotalAmount { get; set; }

    public OrderStatuses Status { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

