using PalidArt.Core.Enums;

namespace PalidArt.BL.DTOs.Basket;

public class BasketItemPostDTO
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; } = 1;
    public Sizes? SelectedSize { get; set; }
    public string? AdditionalNotes { get; set; }
    public bool HasBalloons { get; set; }
    public GiftOptions Gift { get; set; } = GiftOptions.None;
}
