namespace PalidArt.BL.Common.Settings;
public class KapitalBankOptions
{
    public string BaseUrl { get; set; } = default!;
    public string Username { get; set; } = default!;
    public string Password { get; set; } = default!;

    // Ödəniş səhifəsinin (HPP) ünvanı. Bank cavabında hppUrl gəlməsə bu istifadə olunur.
    // Test: https://txpgtst.kapitalbank.az/flex  —  Prod: Kapital-ın verdiyi ünvan
    public string? HppUrl { get; set; }
}