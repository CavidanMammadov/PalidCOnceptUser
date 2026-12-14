using PalidArt.Core.Entities.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace PalidArt.Core.Entities;

public class Product : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; }
    [NotMapped]
    public decimal DisplayPrice => DiscountedPrice ?? Price;
    public bool IsActive { get; set; } = true;
    public string? ImageUrl { get; set; }
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public Sizes Sizes { get; set; }

    public ICollection<ProductTranslation> Translations { get; set; } = new List<ProductTranslation>();
    public ICollection<ProductImage> Images { get; set; } = [];
    public ICollection<Wishlist> Wishlists { get; set; } = [];
}
