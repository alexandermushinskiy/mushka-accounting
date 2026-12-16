using Mediator;

namespace Mushka.Application.Orders.Commands;

public sealed record CreateOrderCommand(OrderData Order) : ICommand;
