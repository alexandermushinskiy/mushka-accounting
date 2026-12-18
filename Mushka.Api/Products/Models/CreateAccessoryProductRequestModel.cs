using System.ComponentModel.DataAnnotations;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Api.Products.Models;

/// <summary>Packaging or Auxiliary.</summary>
public class CreateAccessoryProductRequestModel
{
    [Required]
    public string Name { get; set; }

    public string Description { get; set; }

    [Required]
    public ProductType Type { get; set; }

    [Required]
    public string Sku { get; set; }

    public decimal Price { get; set; }
}
