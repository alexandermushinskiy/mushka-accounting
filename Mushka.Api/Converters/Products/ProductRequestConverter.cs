using System;
using Mushka.Api.ClientModels.Product;
using Mushka.Application.Products.Commands;

namespace Mushka.Api.Converters.Products;

/// <summary>Required fields are checked by model validation before the converter runs.</summary>
public sealed class ProductRequestConverter : IProductRequestConverter
{
    public CreateHosieryProductCommand ToCreateCommand(CreateHosieryProductRequestModel request)
        => new(
            request.Name,
            request.Description,
            request.Type,
            request.KnitType!.Value,
            request.Height!.Value,
            request.Sku,
            request.Size,
            request.Price);

    public UpdateHosieryProductCommand ToUpdateCommand(Guid id, UpdateHosieryProductRequestModel request)
        => new(
            id,
            request.Name,
            request.Description,
            request.KnitType!.Value,
            request.Height!.Value,
            request.Sku,
            request.Size,
            request.Price);

    public CreateAccessoryProductCommand ToCreateCommand(CreateAccessoryProductRequestModel request) =>
        new(request.Name, request.Description, request.Type, request.Sku, request.Price);

    public UpdateAccessoryProductCommand ToUpdateCommand(Guid id, UpdateAccessoryProductRequestModel request) =>
        new(id, request.Name, request.Description, request.Sku, request.Price);
}
