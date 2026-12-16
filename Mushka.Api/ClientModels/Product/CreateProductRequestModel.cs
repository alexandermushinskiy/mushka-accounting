using System.ComponentModel.DataAnnotations;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Api.ClientModels.Product;

public class CreateProductRequestModel
{
    [Required]
    public string Name { get; set; }

    public string Description { get; set; }

    [Required]
    public ProductType Type { get; set; }

    [Required]
    public string Sku { get; set; }

    public decimal Price { get; set; }

    public string Size { get; set; }

    /// <summary>Hosiery only (Socks, KneeHighs, Stockings).</summary>
    public KnitType? KnitType { get; set; }

    /// <summary>Hosiery only, in centimeters.</summary>
    public int? Height { get; set; }
}
