namespace PalidArt.BL.DTOs.Auth;

public class VerifyOtpDTO
{
    public string Identifier { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? GuestId { get; set; }
}