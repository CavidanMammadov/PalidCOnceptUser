using PalidArt.BL.Common.Models.PaymentModels.Response;
using PalidArt.BL.DTOs.Payment;

namespace PalidArt.BL.Services.Abstracts.External;
public interface IKapitalPaymentService
{
    Task<KapitalCreateOrderResponse> CreateOrderAsync(decimal amount, string description, string redirectUrl);
    Task<KapitalGetOrderDetailResponse> GetOrderDetailsAsync(long orderId, string password);
    Task<PaymentStatusResultDTO> GetPaymentStatusAsync(KapitalGetOrderDetailResponse orderDetails);
}
