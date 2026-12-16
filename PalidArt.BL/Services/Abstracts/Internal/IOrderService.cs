using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.Order;

namespace PalidArt.BL.Services.Abstracts.Internal;

public interface IOrderService
{
    /// <summary>Səbəti sifarişə çevirir, səbəti boşaldır, email və admin bildirişi göndərir.</summary>
    Task<Response<OrderResponse>> CheckoutAsync(string? userId, string? guestId, CheckoutRequest request);

    /// <summary>Səbətdən WhatsApp qaiməsi hazırlayır. Səbətə toxunmur və sifariş yaratmır.</summary>
    Task<Response<WhatsAppOrderDTO>> GetWhatsAppOrderAsync(string? userId, string? guestId, CancellationToken ct = default);
}
