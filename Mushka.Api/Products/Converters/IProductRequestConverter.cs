using System;
using Mushka.Api.Products.Models;
using Mushka.Application.Products.Commands;

namespace Mushka.Api.Products.Converters;

public interface IProductRequestConverter
{
    CreateHosieryProductCommand ToCreateCommand(CreateHosieryProductRequestModel request);

    UpdateHosieryProductCommand ToUpdateCommand(Guid id, UpdateHosieryProductRequestModel request);

    CreateAccessoryProductCommand ToCreateCommand(CreateAccessoryProductRequestModel request);

    UpdateAccessoryProductCommand ToUpdateCommand(Guid id, UpdateAccessoryProductRequestModel request);
}
