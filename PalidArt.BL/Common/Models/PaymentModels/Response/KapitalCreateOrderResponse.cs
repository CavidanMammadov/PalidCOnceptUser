using PalidArt.BL.DTOs.Payment;

namespace PalidArt.BL.Common.Models.PaymentModels.Response;
public class KapitalCreateOrderResponse
{
    public KapitalCreateOrderResponseDTO Order { get; set; } = default!;
    public string PaymentLink { get; set; } = default!;
}
