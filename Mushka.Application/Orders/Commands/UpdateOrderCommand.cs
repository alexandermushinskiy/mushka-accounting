using System;
using Mediator;

namespace Mushka.Application.Orders.Commands;

public sealed record UpdateOrderCommand(Guid Id, OrderData Order) : ICommand;
