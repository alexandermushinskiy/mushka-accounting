using System;
using Mushka.Api.ClientModels.Product;
using Mushka.Application.Products.Commands;

namespace Mushka.Api.Converters.Products;

public interface IProductRequestConverter
{
    CreateHosieryProductCommand ToCreateCommand(CreateHosieryProductRequestModel request);

    UpdateHosieryProductCommand ToUpdateCommand(Guid id, UpdateHosieryProductRequestModel request);

    CreateAccessoryProductCommand ToCreateCommand(CreateAccessoryProductRequestModel request);

    UpdateAccessoryProductCommand ToUpdateCommand(Guid id, UpdateAccessoryProductRequestModel request);
}
