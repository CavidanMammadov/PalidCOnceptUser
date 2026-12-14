using PalidArt.Core.Entities;
using PalidArt.Core.Enums;

namespace PalidArt.BL.Common;

public static class ProductPricing
{
    public static decimal ResolveUnitPrice(Product product) => product.DiscountedPrice ?? product.Price;

    public const decimal BalloonsPrice = 5m;
    public const decimal FruitBasketPrice = 20m;
    public const decimal ChocolatePrice = 15m;


    public static decimal GetStartingPrice(Product product) => ResolveUnitPrice(product);
}
