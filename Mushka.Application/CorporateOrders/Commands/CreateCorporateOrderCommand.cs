using Mediator;

namespace Mushka.Application.CorporateOrders.Commands;

public sealed record CreateCorporateOrderCommand(CorporateOrderData Order) : ICommand;
