using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;
public class ProductImage : AuditableEntity
{
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public string? ImageUrl { get; set; }

}
