using PalidArt.Core.Enums;

namespace PalidArt.BL.DTOs.Basket;

public class BasketItemGetDTO
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public Sizes? SelectedSize { get; set; }
    public string? AdditionalNotes { get; set; }
    public bool HasBalloons { get; set; }
    public GiftOptions Gift { get; set; }
    /// <summary>Balon / hədiyyə əlavələrinin vahid qiymətə daxil olan hissəsi.</summary>
    public decimal ExtrasPrice { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}
