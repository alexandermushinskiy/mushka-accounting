using System;
using Mushka.Api.ClientModels.Product;
using Mushka.Application.Products.Commands;

namespace Mushka.Api.Converters.Products;

public sealed class ProductRequestConverter : IProductRequestConverter
{
    public CreateProductCommand ToCreateCommand(CreateProductRequestModel request) =>
        new(request.Name, request.Description, request.Type, request.Sku, request.Price, request.Size, request.KnitType, request.Height);

    public UpdateProductCommand ToUpdateCommand(Guid id, UpdateProductRequestModel request) =>
        new(id, request.Name, request.Description, request.Sku, request.Price, request.Size, request.KnitType, request.Height);
}
