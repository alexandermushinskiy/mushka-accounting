using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Application.Supplies.Commands;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Procurement.Supplies.Events;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Supplies.Commands;

public class SupplyCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ISupplyRepository> _supplyRepository;
    private readonly Mock<IGuidProvider> _guidProvider;
    private readonly SupplyCommandHandler _handler;

    public SupplyCommandHandlerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _supplyRepository = new Mock<ISupplyRepository>();
        _guidProvider = new Mock<IGuidProvider>();
        _unitOfWork
            .Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _guidProvider.Setup(provider => provider.NewGuid()).Returns(Guid.NewGuid);
        _handler = new SupplyCommandHandler(_unitOfWork.Object, _supplyRepository.Object, _guidProvider.Object);
    }

    [Fact]
    public async Task Create_InsertsSupplyWithSkuLines_CalculatesTotals_AndSaves()
    {
        var command = new CreateSupplyCommand(
            Data(prepayment: 10, prepaymentMethod: PaymentMethod.Cash, deliveryCost: 3, deliveryMethod: PaymentMethod.LiqPay, bankFee: 1),
            new[] { new SupplyLineData("sku-1", 4, 5, 6) });
        Supply inserted = null!;
        _supplyRepository
            .Setup(repository => repository.InsertAsync(It.IsAny<Supply>(), It.IsAny<CancellationToken>()))
            .Callback<Supply, CancellationToken>((supply, _) => inserted = supply)
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        inserted.Should().NotBeNull();
        inserted.Lines.Should().ContainSingle()
            .Which.Should().Match<SupplyLine>(line => line.Sku.Value == "SKU-1" && line.Quantity.Value == 4);
        inserted.Cost.Value.Should().Be(20);
        inserted.TotalCost.Value.Should().Be(24);
        inserted.Prepayment?.Method.Should().Be(PaymentMethod.Cash);
        inserted.DeliveryPayment?.Sum.Value.Should().Be(3);
        inserted.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<SupplyRecorded>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_WhenPaymentsAreZeroOrMissing_StoresNoPayments()
    {
        var command = new CreateSupplyCommand(
            Data(prepayment: 0, prepaymentMethod: null, deliveryCost: null, deliveryMethod: null, bankFee: null),
            new[] { new SupplyLineData("sku-1", 1, 5, 6) });
        Supply inserted = null!;
        _supplyRepository
            .Setup(repository => repository.InsertAsync(It.IsAny<Supply>(), It.IsAny<CancellationToken>()))
            .Callback<Supply, CancellationToken>((supply, _) => inserted = supply)
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        inserted.Prepayment.Should().BeNull();
        inserted.DeliveryPayment.Should().BeNull();
        inserted.BankFee.Value.Should().Be(0);
    }

    [Fact]
    public async Task Create_WhenPaymentHasNoMethod_Throws_AndDoesNotSave()
    {
        var command = new CreateSupplyCommand(
            Data(prepayment: 10, prepaymentMethod: null),
            new[] { new SupplyLineData("sku-1", 1, 5, 6) });

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<ApplicationValidationException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_WhenThereAreNoLines_Throws_AndDoesNotSave()
    {
        var command = new CreateSupplyCommand(Data(), new List<SupplyLineData>());

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<BusinessLogicException>();
        _supplyRepository.Verify(
            repository => repository.InsertAsync(It.IsAny<Supply>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Update_WhenSupplyIsMissing_ThrowsEntityNotFoundException()
    {
        var command = new UpdateSupplyCommand(Guid.NewGuid(), Data(), new[] { new SupplyLineData("sku-1", 1, 5, 6) });
        _supplyRepository
            .Setup(repository => repository.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_ChangesSupply_RaisesRevised_AndSaves()
    {
        var supply = ExistingSupply("SKU-1", 2);
        supply.ClearDomainEvents();
        var command = new UpdateSupplyCommand(supply.Id, Data(), new[] { new SupplyLineData("sku-1", 5, 5, 6) });
        _supplyRepository
            .Setup(repository => repository.GetByIdAsync(supply.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(supply);

        await _handler.Handle(command, CancellationToken.None);

        supply.Lines.Single().Quantity.Value.Should().Be(5);
        supply.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<SupplyRevised>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_WhenSupplyIsMissing_ThrowsEntityNotFoundException()
    {
        var id = Guid.NewGuid();
        _supplyRepository
            .Setup(repository => repository.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(new DeleteSupplyCommand(id), CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _supplyRepository.Verify(repository => repository.Delete(It.IsAny<Supply>()), Times.Never);
    }

    [Fact]
    public async Task Delete_RaisesDeleted_RemovesSupply_AndSaves()
    {
        var supply = ExistingSupply("SKU-1", 2);
        _supplyRepository
            .Setup(repository => repository.GetByIdAsync(supply.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(supply);

        await _handler.Handle(new DeleteSupplyCommand(supply.Id), CancellationToken.None);

        supply.DomainEvents.Should().ContainSingle(domainEvent => domainEvent is SupplyDeleted);
        _supplyRepository.Verify(repository => repository.Delete(supply), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static SupplyData Data(
        decimal? prepayment = null,
        PaymentMethod? prepaymentMethod = null,
        decimal? deliveryCost = null,
        PaymentMethod? deliveryMethod = null,
        decimal? bankFee = null) =>
        new SupplyData(
            Guid.NewGuid(),
            new DateTime(2024, 6, 1),
            new DateTime(2024, 6, 2),
            "winter",
            prepayment,
            prepaymentMethod,
            PaymentMethod.TransferToBankAccount,
            deliveryCost,
            deliveryMethod,
            bankFee,
            "note");

    private static Supply ExistingSupply(string sku, int quantity) =>
        new Supply(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "old",
            new DateTime(2024, 5, 1),
            new DateTime(2024, 5, 2),
            PaymentMethod.Cash,
            new[] { new SupplyLine(new Sku(sku), new Quantity(quantity), new Money(5), new Money(6)) });
}
