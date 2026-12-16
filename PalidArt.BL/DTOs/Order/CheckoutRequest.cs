namespace PalidArt.BL.DTOs.Order;

public class CheckoutRequest
{
    public string CustomerName { get; set; } = null!;
    public string CustomerPhone { get; set; } = null!;
    public string? CustomerNotes { get; set; }
}

public class OrderResponse
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = null!;
}

public class WhatsAppOrderDTO
{
    /// <summary>Hazır mesajla açılan wa.me linki.</summary>
    public string Url { get; set; } = null!;
    /// <summary>Qaimə mətni (önizləmə üçün).</summary>
    public string Message { get; set; } = null!;
    public decimal TotalAmount { get; set; }
}
