namespace PalidArt.BL.DTOs.Order;

public class ConfirmPaymentDTO
{
    // Kapital Bank-ın order ID-si (rəqəmdir). Bank redirect zamanı ?ID=... kimi qaytarır.
    public long OrderId { get; set; }
}