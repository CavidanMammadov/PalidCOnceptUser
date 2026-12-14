using PalidArt.BL.Common.Models.PaymentModels.Response;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.Order;

namespace PalidArt.BL.Services.Abstracts.Internal;

public interface IOrderService
{
    Task<Response<KapitalCreateOrderResponse>> CheckoutAsync(string? userId, string? guestId, CheckoutRequest request);
    Task<Response<OrderResponse>> ConfirmPaymentAsync(ConfirmPaymentDTO confirmDTO);

    /// <summary>Hər çatdırılma üsulunun haqqı (checkout-da göstərmək üçün; hesablama ilə eyni mənbədən).</summary>
    IReadOnlyList<DeliveryFeeDTO> GetDeliveryFees();
}
