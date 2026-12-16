namespace PalidArt.BL.DTOs.Basket;

public class BasketItemGetDTO
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public string? AdditionalNotes { get; set; }
    /// <summary>false olarsa məhsul satışdan çıxarılıb; sifarişdən əvvəl səbətdən silinməlidir.</summary>
    public bool IsAvailable { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}
