using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Orders.Commands;

/// <summary>
/// Handles create, update and delete of orders. Stock is not touched here: the order raises
/// events and <see cref="Events.OrderEventHandler"/> moves the goods inside the same unit of work.
/// </summary>
public sealed class OrderCommandHandler :
    ICommandHandler<CreateOrderCommand>,
    ICommandHandler<UpdateOrderCommand>,
    ICommandHandler<DeleteOrderCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderRepository _orderRepository;
    private readonly IGuidProvider _guidProvider;

    public OrderCommandHandler(
        IUnitOfWork unitOfWork,
        IOrderRepository orderRepository,
        IGuidProvider guidProvider)
    {
        _unitOfWork = unitOfWork;
        _orderRepository = orderRepository;
        _guidProvider = guidProvider;
    }

    public async ValueTask<Unit> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var data = command.Order;
        var lines = ConvertToLines(data.Lines);
        var number = new OrderNumber(data.Number);
        await EnsureNumberIsUnique(number, cancellationToken);

        var order = new Order(
            _guidProvider.NewGuid(),
            number,
            ConvertToCustomer(data.Customer),
            ConvertToType(data),
            data.OrderDate,
            data.PaymentMethod,
            lines,
            new Discount(data.Discount ?? 0),
            new DeliveryAddress(data.City, data.Region),
            data.Notes);

        await _orderRepository.InsertAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(UpdateOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await GetOrder(command.Id, cancellationToken);

        var data = command.Order;
        var lines = ConvertToLines(data.Lines);
        var number = new OrderNumber(data.Number);
        if (number != order.Number)
        {
            await EnsureNumberIsUnique(number, cancellationToken);
        }

        order.Update(
            number,
            ConvertToCustomer(data.Customer),
            ConvertToType(data),
            data.OrderDate,
            data.PaymentMethod,
            lines,
            new Discount(data.Discount ?? 0),
            new DeliveryAddress(data.City, data.Region),
            data.Notes);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(DeleteOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await GetOrder(command.OrderId, cancellationToken);
        order.Delete();

        _orderRepository.Delete(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private async Task<Order> GetOrder(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(order, OrderErrors.OrderNotFound);

        return order!;
    }

    private async Task EnsureNumberIsUnique(OrderNumber number, CancellationToken cancellationToken)
    {
        if (await _orderRepository.ExistsAsync(number, cancellationToken))
        {
            throw new ConflictException(OrderErrors.OrderNumberExist);
        }
    }

    private static CustomerInfo ConvertToCustomer(OrderCustomerData data) =>
        new(
            new PersonName(data.FirstName, data.LastName),
            new PhoneNumber(data.Phone),
            string.IsNullOrWhiteSpace(data.Email) ? null : new EmailAddress(data.Email));

    private static OrderType ConvertToType(OrderData data) =>
        data.IsWholesale ? OrderType.Wholesale : OrderType.Retail;

    private static List<OrderLine> ConvertToLines(IEnumerable<OrderLineData> lines) =>
        (lines ?? Enumerable.Empty<OrderLineData>())
            .Select(line => new OrderLine(
                new Sku(line.Sku),
                new Quantity(line.Quantity),
                new Money(line.UnitPrice),
                new Money(line.CostPrice)))
            .ToList();
}











