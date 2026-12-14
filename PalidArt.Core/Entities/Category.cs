using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;

public class Category : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<CategoryTranslation> Translations { get; set; } = new List<CategoryTranslation>();
}
