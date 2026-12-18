using System.ComponentModel.DataAnnotations;

namespace Mushka.Api.ClientModels.Product;

public class UpdateAccessoryProductRequestModel
{
    [Required]
    public string Name { get; set; }

    public string Description { get; set; }

    [Required]
    public string Sku { get; set; }

    public decimal Price { get; set; }
}
