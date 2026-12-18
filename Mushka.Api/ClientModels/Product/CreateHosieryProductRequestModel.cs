using System.ComponentModel.DataAnnotations;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Api.ClientModels.Product;

/// <summary>Socks, KneeHighs or Stockings.</summary>
public class CreateHosieryProductRequestModel
{
    [Required]
    public string Name { get; set; }

    public string Description { get; set; }

    [Required]
    public ProductType Type { get; set; }

    [Required]
    public KnitType? KnitType { get; set; }

    /// <summary>In centimeters.</summary>
    [Required]
    public int? Height { get; set; }

    [Required]
    public string Sku { get; set; }

    [Required]
    public string Size { get; set; }

    public decimal Price { get; set; }
}
