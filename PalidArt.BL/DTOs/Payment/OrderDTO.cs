namespace PalidArt.BL.DTOs.Payment;
public class OrderDTO
{
    public long Id { get; set; }
    public string Status { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = null!;

    public string? TdsV2AuthStatus { get; set; }

    public List<TransactionDTO> Trans { get; set; } = [];
    public SrcTokenDTO? SrcToken { get; set; }
}
