namespace PalidArt.BL.Common.Models.PaymentModels.Request;
public class KapitalOrder
{
    public string TypeRid { get; set; } = "Order_SMS";
    public string Amount { get; set; } = default!;
    public string Currency { get; set; } = "AZN";
    public string Language { get; set; } = "az";
    public string Description { get; set; } = default!;
    public string HppRedirectUrl { get; set; } = default!;
    public string[] HppCofCapturePurposes { get; set; } = [];
}

