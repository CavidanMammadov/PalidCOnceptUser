using PalidArt.Core.Entities.Common;
using PalidArt.Core.Enums;

namespace PalidArt.Core.Entities;

public class Order : AuditableEntity
{
    public string? UserId { get; set; }
    public string? GuestId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string? RecipientPhone { get; set; }

    public DeliveryMethod DeliveryMethod { get; set; }
    public string? DeliveryAdress { get; set; }
    public DateTime DeliveryTime { get; set; }
    public string DeliveryInterval { get; set; } = string.Empty;

    public string? CardMessage { get; set; }
    public bool IsAnonymous { get; set; }
    public string? CustomerNotes { get; set; }

    public decimal ItemsTotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal TotalAmount { get; set; }

    public OrderStatuses Status { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

