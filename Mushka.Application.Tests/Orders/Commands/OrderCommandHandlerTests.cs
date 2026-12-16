using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Application.Orders.Commands;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.Sales.Orders.Events;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Orders.Commands;

public class OrderCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IOrderRepository> _orderRepository;
    private readonly Mock<IGuidProvider> _guidProvider;
    private readonly OrderCommandHandler _handler;

    public OrderCommandHandlerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _orderRepository = new Mock<IOrderRepository>();
        _guidProvider = new Mock<IGuidProvider>();

        _unitOfWork
            .Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _guidProvider.Setup(provider => provider.NewGuid()).Returns(Guid.NewGuid);
        _handler = new OrderCommandHandler(
            _unitOfWork.Object,
            _orderRepository.Object,
            _guidProvider.Object);
    }

    [Fact]
    public async Task Create_InsertsOrderWithCustomerAndSkuLines_AndSaves()
    {
        var command = CreateCommand(discount: 10, isWholesale: true);
        Order inserted = null!;
        _orderRepository
            .Setup(repository => repository.InsertAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) => inserted = order)
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        inserted.Should().NotBeNull();
        inserted.Number.Value.Should().Be("O-1");
        inserted.Customer.Should().Be(new CustomerInfo(new PersonName("Ann", "Smith"), new PhoneNumber("0501234567"), new EmailAddress("ann@example.com")));
        inserted.Type.Should().Be(OrderType.Wholesale);
        inserted.PaymentMethod.Should().Be(PaymentMethod.Cash);
        inserted.Discount.Percent.Should().Be(10);
        inserted.DeliveryAddress?.Region.Should().Be("Kyivska");
        inserted.DeliveryAddress?.City.Should().Be("Kyiv");
        inserted.Lines.Should().ContainSingle()
            .Which.Should().Match<OrderLine>(line => line.Sku.Value == "SKU-1" && line.Quantity.Value == 2);
        // 2 x 40 = 80, minus 10% = 72; cost 2 x 15 = 30
        inserted.Total.Value.Should().Be(72);
        inserted.Profit.Should().Be(42);
        inserted.DomainEvents.Should().ContainSingle(e => e is OrderRecorded);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_WhenDiscountIsMissing_UsesNoDiscount_AndRetailType()
    {
        var command = CreateCommand(discount: null, isWholesale: false);
        Order inserted = null!;
        _orderRepository
            .Setup(repository => repository.InsertAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) => inserted = order)
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        inserted.Discount.Percent.Should().Be(0);
        inserted.Type.Should().Be(OrderType.Retail);
        inserted.Total.Value.Should().Be(80);
    }

    [Fact]
    public async Task Create_WhenOrderHasNoLines_ThrowsBusinessLogicException()
    {
        var command = CreateCommand() with { Order = Data() with { Lines = new List<OrderLineData>() } };

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<BusinessLogicException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_WhenNumberAlreadyExists_ThrowsBusinessRuleException_AndDoesNotSave()
    {
        var command = CreateCommand();
        _orderRepository
            .Setup(repository => repository.ExistsAsync(new OrderNumber("o-1"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<ConflictException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_WhenNumberChangesToExistingOne_ThrowsBusinessRuleException()
    {
        var order = NewOrder(quantity: 2);
        var command = UpdateCommand(order.Id) with { Order = Data() with { Number = "o-2" } };
        SetupOrder(order);
        _orderRepository
            .Setup(repository => repository.ExistsAsync(new OrderNumber("o-2"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<ConflictException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_WhenNumberIsUnchanged_DoesNotCheckDuplicates()
    {
        var order = NewOrder(quantity: 2);
        var command = UpdateCommand(order.Id);
        SetupOrder(order);

        await _handler.Handle(command, CancellationToken.None);

        _orderRepository.Verify(
            repository => repository.ExistsAsync(It.IsAny<OrderNumber>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Update_WhenOrderIsMissing_ThrowsNotFoundException()
    {
        var command = UpdateCommand(Guid.NewGuid());
        _orderRepository
            .Setup(repository => repository.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_ChangedQuantities_RaisesOrderRevised_AndSaves()
    {
        var order = NewOrder(quantity: 2);
        var command = UpdateCommand(order.Id, quantity: 5);
        SetupOrder(order);
        order.ClearDomainEvents();

        await _handler.Handle(command, CancellationToken.None);

        order.Lines.Should().ContainSingle().Which.Quantity.Value.Should().Be(5);
        order.DomainEvents.Should().ContainSingle(e => e is OrderRevised);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_WhenOnlyPriceChanges_DoesNotRaiseOrderRevised()
    {
        var order = NewOrder(quantity: 2);
        var command = UpdateCommand(order.Id, quantity: 2, unitPrice: 99);
        SetupOrder(order);
        order.ClearDomainEvents();

        await _handler.Handle(command, CancellationToken.None);

        order.DomainEvents.Should().BeEmpty();
        order.Total.Value.Should().Be(198);
    }

    [Fact]
    public async Task Update_ReplacesCustomerDetails()
    {
        var order = NewOrder(quantity: 2);
        var command = UpdateCommand(order.Id, quantity: 2) with
        {
            Order = Data() with { Customer = new OrderCustomerData("Bob", "Brown", "0507654321", null) }
        };
        SetupOrder(order);

        await _handler.Handle(command, CancellationToken.None);

        order.Customer.Should().Be(new CustomerInfo(new PersonName("Bob", "Brown"), new PhoneNumber("0507654321")));
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_WhenOrderIsMissing_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _orderRepository
            .Setup(repository => repository.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(new DeleteOrderCommand(id), CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
    }

    [Fact]
    public async Task Delete_RaisesOrderDeleted_RemovesOrder_AndSaves()
    {
        var order = NewOrder(quantity: 2);
        SetupOrder(order);
        order.ClearDomainEvents();

        await _handler.Handle(new DeleteOrderCommand(order.Id), CancellationToken.None);

        order.DomainEvents.OfType<OrderDeleted>().Should().ContainSingle();
        _orderRepository.Verify(repository => repository.Delete(order), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private void SetupOrder(Order order) =>
        _orderRepository
            .Setup(repository => repository.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

    private static CustomerInfo NewCustomer() =>
        new CustomerInfo(new PersonName("Ann", "Smith"), new PhoneNumber("0501234567"), new EmailAddress("ann@example.com"));

    private static Order NewOrder(int quantity) =>
        new Order(
            Guid.NewGuid(),
            new OrderNumber("O-1"),
            NewCustomer(),
            OrderType.Retail,
            new DateTime(2024, 3, 1),
            PaymentMethod.Cash,
            new List<OrderLine> { new OrderLine(new Sku("SKU-1"), new Quantity(quantity), new Money(40), new Money(15)) });

    private static OrderData Data(int? discount = null, bool isWholesale = false, int quantity = 2, decimal unitPrice = 40) =>
        new OrderData(
            "o-1",
            new DateTime(2024, 3, 1),
            PaymentMethod.Cash,
            discount,
            "Kyivska",
            "Kyiv",
            isWholesale,
            "note",
            new OrderCustomerData("Ann", "Smith", "0501234567", "ann@example.com"),
            new List<OrderLineData> { new OrderLineData("sku-1", quantity, unitPrice, 15) });

    private static CreateOrderCommand CreateCommand(int? discount = null, bool isWholesale = false) =>
        new CreateOrderCommand(Data(discount, isWholesale));

    private static UpdateOrderCommand UpdateCommand(Guid id, int quantity = 2, decimal unitPrice = 40) =>
        new UpdateOrderCommand(id, Data(quantity: quantity, unitPrice: unitPrice));
}





