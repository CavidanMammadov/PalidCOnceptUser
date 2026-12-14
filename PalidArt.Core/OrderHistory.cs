using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;

public class OrderHistory : AuditableEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    // Kapital Bank-ın order ID-si (rəqəm)
    public long PaymentOrderId { get; set; }
    public string PaymentPassword { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pending";
    public bool IsFinished { get; set; } = false;
}