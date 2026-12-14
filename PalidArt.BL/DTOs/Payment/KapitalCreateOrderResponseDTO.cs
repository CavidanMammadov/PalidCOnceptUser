namespace PalidArt.BL.DTOs.Payment;
public class KapitalCreateOrderResponseDTO
{
    public long Id { get; set; }
    public string HppUrl { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string Status { get; set; } = default!;
    public string Cvv2AuthStatus { get; set; } = default!;
    public string Secret { get; set; } = default!;
}
