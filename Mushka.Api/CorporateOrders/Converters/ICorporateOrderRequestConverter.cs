using System;
using Mushka.Api.CorporateOrders.Models;
using Mushka.Application.CorporateOrders.Commands;

namespace Mushka.Api.CorporateOrders.Converters;

public interface ICorporateOrderRequestConverter
{
    CreateCorporateOrderCommand ToCreateCommand(CorporateOrderRequestModel request);

    UpdateCorporateOrderCommand ToUpdateCommand(Guid id, CorporateOrderRequestModel request);
}
