using Mushka.Domain.SharedKernel.Exceptions;

namespace Mushka.Application.Products;

/// <summary>
/// Error codes the client relies on (camelCase).
/// </summary>
public static class ProductErrors
{
    public static readonly Error ProductNotFound = new("productNotFound", "The product is not found.");

    // The legacy "vendor code" is the SKU in the new model.
    public static readonly Error ProductWithVendorCodeExist = new("productWithVendorCodeExist", "A product with this SKU already exists.");

    // Hosiery and accessories are updated through different endpoints.
    public static readonly Error ProductIsNotHosiery = new("productIsNotHosiery", "The product is not hosiery.");
    public static readonly Error ProductIsNotAccessory = new("productIsNotAccessory", "The product is not an accessory.");
}