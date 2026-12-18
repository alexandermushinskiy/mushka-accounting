using System;
using Mushka.Api.Supplies.Models;
using Mushka.Application.Supplies.Commands;

namespace Mushka.Api.Supplies.Converters;

public interface ISupplyRequestConverter
{
    CreateSupplyCommand ToCreateCommand(SupplyRequestModel request);

    UpdateSupplyCommand ToUpdateCommand(Guid id, SupplyRequestModel request);
}
