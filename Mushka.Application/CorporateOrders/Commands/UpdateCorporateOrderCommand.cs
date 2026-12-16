using System;
using Mediator;

namespace Mushka.Application.CorporateOrders.Commands;

public sealed record UpdateCorporateOrderCommand(Guid Id, CorporateOrderData Order) : ICommand;
