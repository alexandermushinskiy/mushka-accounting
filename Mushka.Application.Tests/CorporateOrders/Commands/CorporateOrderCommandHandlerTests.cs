using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Abstractions;
using Mushka.Application.CorporateOrders.Commands;
using Mushka.Application.Exceptions;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.CorporateOrders.Commands;

public class CorporateOrderCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ICorporateOrderRepository> _repository;
    private readonly Mock<IGuidProvider> _guidProvider;
    private readonly CorporateOrderCommandHandler _handler;

    public CorporateOrderCommandHandlerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _repository = new Mock<ICorporateOrderRepository>();
        _guidProvider = new Mock<IGuidProvider>();

        _unitOfWork
            .Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _guidProvider.Setup(provider => provider.NewGuid()).Returns(Guid.NewGuid);
        _handler = new CorporateOrderCommandHandler(_unitOfWork.Object, _repository.Object, _guidProvider.Object);
    }

    [Fact]
    public async Task Create_InsertsOrderMappedFromCommand_AndSaves()
    {
        var id = Guid.NewGuid();
        _guidProvider.Setup(provider => provider.NewGuid()).Returns(id);
        CorporateOrder inserted = null!;
        _repository
            .Setup(repository => repository.InsertAsync(It.IsAny<CorporateOrder>(), It.IsAny<CancellationToken>()))
            .Callback<CorporateOrder, CancellationToken>((order, _) => inserted = order)
            .Returns(Task.CompletedTask);

        await _handler.Handle(new CreateCorporateOrderCommand(OrderData()), CancellationToken.None);

        inserted.Should().NotBeNull();
        inserted.Id.Should().Be(id);
        inserted.Number.Value.Should().Be("CO-1");
        inserted.OrderDate.Should().Be(new DateTime(2024, 3, 1));
        inserted.PaymentMethod.Should().Be(PaymentMethod.TransferToCard);
        inserted.Client.CompanyName.Should().Be("Acme");
        inserted.Client.ContactPerson.Should().Be("Ann");
        inserted.Client.Phone.Should().Be("123");
        inserted.Client.Email.Should().Be("ann@example.com");
        inserted.DeliveryAddress?.City.Should().Be("Kyiv");
        inserted.DeliveryAddress?.Region.Should().Be("Kyivska");
        inserted.Tax.Percent.Should().Be(5);
        inserted.Prepayment.Should().Be(new Payment(new Money(50), PaymentMethod.Cash));
        inserted.DeliveryPayment.Should().Be(new Payment(new Money(20), PaymentMethod.LiqPay));
        inserted.Notes.Should().Be("note");
        inserted.Lines.Should().ContainSingle(line =>
            line.Name == "Socks" &&
            line.Quantity.Value == 3 &&
            line.UnitPrice.Value == 40 &&
            line.CostPrice.Value == 15);
        // 3 * 40 = 120, +5% tax = 126; profit = 120 - 3 * 15 = 75
        inserted.Total.Value.Should().Be(126);
        inserted.Profit.Should().Be(75);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_WithoutTaxAndPayments_UsesNoTaxAndNoPayments()
    {
        CorporateOrder inserted = null!;
        _repository
            .Setup(repository => repository.InsertAsync(It.IsAny<CorporateOrder>(), It.IsAny<CancellationToken>()))
            .Callback<CorporateOrder, CancellationToken>((order, _) => inserted = order)
            .Returns(Task.CompletedTask);
        var data = OrderData() with
        {
            Tax = null,
            Prepayment = null,
            PrepaymentMethod = null,
            DeliveryCost = 0,
            DeliveryCostMethod = null
        };

        await _handler.Handle(new CreateCorporateOrderCommand(data), CancellationToken.None);

        inserted.Tax.IsNone.Should().BeTrue();
        inserted.Prepayment.Should().BeNull();
        inserted.DeliveryPayment.Should().BeNull();
        inserted.Total.Value.Should().Be(120);
    }

    [Fact]
    public async Task Create_WithNegativePaymentAmounts_TreatsThemAsNoPayment()
    {
        CorporateOrder inserted = null!;
        _repository
            .Setup(repository => repository.InsertAsync(It.IsAny<CorporateOrder>(), It.IsAny<CancellationToken>()))
            .Callback<CorporateOrder, CancellationToken>((order, _) => inserted = order)
            .Returns(Task.CompletedTask);
        var data = OrderData() with
        {
            Prepayment = -10,
            PrepaymentMethod = null,
            DeliveryCost = -5,
            DeliveryCostMethod = null
        };

        await _handler.Handle(new CreateCorporateOrderCommand(data), CancellationToken.None);

        inserted.Prepayment.Should().BeNull();
        inserted.DeliveryPayment.Should().BeNull();
    }

    [Fact]
    public async Task Create_WhenPrepaymentHasNoMethod_ThrowsValidationException()
    {
        var data = OrderData() with { PrepaymentMethod = null };

        var exception = await Record.ExceptionAsync(() =>
            _handler.Handle(new CreateCorporateOrderCommand(data), CancellationToken.None).AsTask());

        exception.Should().BeOfType<ApplicationValidationException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_WhenThereAreNoLines_ThrowsBusinessLogicException()
    {
        var data = OrderData() with { Lines = new List<CorporateOrderLineData>() };

        var exception = await Record.ExceptionAsync(() =>
            _handler.Handle(new CreateCorporateOrderCommand(data), CancellationToken.None).AsTask());

        exception.Should().BeOfType<BusinessLogicException>();
        _repository.Verify(
            repository => repository.InsertAsync(It.IsAny<CorporateOrder>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Create_WhenNumberAlreadyExists_ThrowsBusinessRuleException()
    {
        _repository
            .Setup(repository => repository.ExistsAsync(It.Is<OrderNumber>(n => n.Value == "CO-1"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var exception = await Record.ExceptionAsync(() =>
            _handler.Handle(new CreateCorporateOrderCommand(OrderData()), CancellationToken.None).AsTask());

        exception.Should().BeOfType<ConflictException>();
        _repository.Verify(
            repository => repository.InsertAsync(It.IsAny<CorporateOrder>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_WhenNumberIsChangedToExistingOne_ThrowsBusinessRuleException()
    {
        var order = ExistingOrder();
        _repository
            .Setup(repository => repository.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        _repository
            .Setup(repository => repository.ExistsAsync(It.Is<OrderNumber>(n => n.Value == "CO-2"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var exception = await Record.ExceptionAsync(() =>
            _handler.Handle(
                new UpdateCorporateOrderCommand(order.Id, OrderData() with { OrderNumber = "co-2" }),
                CancellationToken.None).AsTask());

        exception.Should().BeOfType<ConflictException>();
        order.Number.Value.Should().Be("CO-1");
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_WhenNumberIsUnchanged_DoesNotCheckUniqueness()
    {
        var order = ExistingOrder();
        _repository
            .Setup(repository => repository.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        await _handler.Handle(
            new UpdateCorporateOrderCommand(order.Id, OrderData() with { OrderNumber = " co-1 " }),
            CancellationToken.None);

        _repository.Verify(
            repository => repository.ExistsAsync(It.IsAny<OrderNumber>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
    [Fact]
    public async Task Update_WhenOrderIsMissing_ThrowsEntityNotFoundWithLegacyKey()
    {
        var command = new UpdateCorporateOrderCommand(Guid.NewGuid(), OrderData());
        _repository
            .Setup(repository => repository.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_ReplacesDataAndAllLines_AndSaves()
    {
        var order = ExistingOrder();
        _repository
            .Setup(repository => repository.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
        var data = OrderData() with
        {
            OrderNumber = "co-2",
            Tax = null,
            Prepayment = null,
            PrepaymentMethod = null,
            Lines = new List<CorporateOrderLineData>
            {
                new CorporateOrderLineData("Hats", 2, 100, 30),
                new CorporateOrderLineData("Socks", 1, 40, 15)
            }
        };

        await _handler.Handle(new UpdateCorporateOrderCommand(order.Id, data), CancellationToken.None);

        order.Number.Value.Should().Be("CO-2");
        order.Prepayment.Should().BeNull();
        order.Tax.IsNone.Should().BeTrue();
        order.Lines.Select(line => line.Name).Should().Equal("Hats", "Socks");
        order.Lines.Should().NotContain(line => line.Name == "Old");
        order.Total.Value.Should().Be(240);
        order.Profit.Should().Be(165); // 240 - (2 * 30 + 15)
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_WhenOrderIsMissing_ThrowsEntityNotFoundWithLegacyKey()
    {
        var command = new DeleteCorporateOrderCommand(Guid.NewGuid());
        _repository
            .Setup(repository => repository.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _repository.Verify(repository => repository.Delete(It.IsAny<CorporateOrder>()), Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Delete_DeletesOrderAndSaves()
    {
        var order = ExistingOrder();
        _repository
            .Setup(repository => repository.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        await _handler.Handle(new DeleteCorporateOrderCommand(order.Id), CancellationToken.None);

        _repository.Verify(repository => repository.Delete(order), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static CorporateOrder ExistingOrder() =>
        new CorporateOrder(
            Guid.NewGuid(),
            new OrderNumber("CO-1"),
            new DateTime(2024, 3, 1),
            new CorporateClient("Acme", null, null, null),
            PaymentMethod.Cash,
            new[]
            {
                new CorporateOrderLineDraft("Old", new Quantity(1), new Money(10), new Money(5))
            });

    private static CorporateOrderData OrderData() =>
        new CorporateOrderData(
            new DateTime(2024, 3, 1),
            "CO-1",
            126,
            PaymentMethod.TransferToCard,
            50,
            PaymentMethod.Cash,
            20,
            PaymentMethod.LiqPay,
            5,
            75,
            "Kyivska",
            "Kyiv",
            "Acme",
            "Ann",
            "123",
            "ann@example.com",
            "note",
            new List<CorporateOrderLineData>
            {
                new CorporateOrderLineData("Socks", 3, 40, 15)
            });
}
