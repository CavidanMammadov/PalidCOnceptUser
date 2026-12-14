namespace PalidArt.BL.DTOs.Payment;
public class TransactionDTO
{
    public string Type { get; set; }
    public string Phase { get; set; }
    public string ApprovalCode { get; set; }
    public string Rrn { get; set; }
    public string PmoResultCode { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
}
