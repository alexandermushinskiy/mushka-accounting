using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Application.Suppliers;
using Mushka.Application.Suppliers.Commands;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Providers;
using Xunit;

namespace Mushka.Application.Tests.Suppliers.Commands;

public class SupplierCommandHandlerTests
{
    private const string CardA = "4111111111111111";
    private const string CardB = "5500000000000004";

    private static readonly DateTime Now = new DateTime(2024, 5, 6, 7, 8, 9);

    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ISupplierRepository> _repository;
    private readonly Mock<IGuidProvider> _guidProvider;
    private readonly Mock<IDateTimeProvider> _dateTimeProvider;
    private readonly SupplierCommandHandler _handler;

    public SupplierCommandHandlerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _repository = new Mock<ISupplierRepository>();
        _guidProvider = new Mock<IGuidProvider>();
        _dateTimeProvider = new Mock<IDateTimeProvider>();
        _unitOfWork
            .Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _guidProvider.Setup(provider => provider.NewGuid()).Returns(Guid.NewGuid);
        _dateTimeProvider.Setup(provider => provider.GetNow()).Returns(Now);
        _handler = new SupplierCommandHandler(
            _unitOfWork.Object,
            _repository.Object,
            _guidProvider.Object,
            _dateTimeProvider.Object);
    }

    [Fact]
    public async Task Create_WhenNameExists_ThrowsBusinessRuleException()
    {
        SetupNameExists(true);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(CreateCommand("Acme"), CancellationToken.None).AsTask());

        exception.Should().BeOfType<ConflictException>()
            .Which.Code.Should().Be(SupplierErrors.SupplierWithNameExist.Code);
        _repository.Verify(repository => repository.InsertAsync(It.IsAny<Supplier>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_WhenNameIsFree_InsertsSupplierWithChildrenAndSaves()
    {
        var command = new CreateSupplierCommand(
            new SupplierData(
                "Acme",
                "Street",
                "acme@example.com",
                "https://acme.example",
                "socks",
                "note",
                new List<ContactPersonData>
                {
                    new ContactPersonData("Ann", "ann@example.com", "123"),
                    new ContactPersonData("Bob", null, null)
                },
                new List<PaymentCardData> { new PaymentCardData(CardA, "Ann") })
            );
        Supplier inserted = null!;
        SetupNameExists(false);
        _repository
            .Setup(repository => repository.InsertAsync(It.IsAny<Supplier>(), It.IsAny<CancellationToken>()))
            .Callback<Supplier, CancellationToken>((supplier, _) => inserted = supplier)
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        inserted.Should().NotBeNull();
        inserted.Id.Should().NotBeEmpty();
        inserted.Name.Should().Be("Acme");
        inserted.Address.Should().Be("Street");
        inserted.Email.Should().Be("acme@example.com");
        inserted.WebSite.Should().Be("https://acme.example");
        inserted.Service.Should().Be("socks");
        inserted.Notes.Should().Be("note");
        inserted.CreatedOn.Should().Be(Now);
        inserted.ContactPersons.Select(c => c.Name).Should().Equal("Ann", "Bob");
        inserted.PaymentCards.Should().ContainSingle(card => card.Number.Value == CardA && card.Owner == "Ann");
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_WhenChildrenAreNull_CreatesSupplierWithoutChildren()
    {
        var command = new CreateSupplierCommand(new SupplierData("Acme", null, null, null, null, null, null, null));
        Supplier? inserted = null;
        SetupNameExists(false);
        _repository
            .Setup(repository => repository.InsertAsync(It.IsAny<Supplier>(), It.IsAny<CancellationToken>()))
            .Callback<Supplier, CancellationToken>((supplier, _) => inserted = supplier)
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        inserted.Should().NotBeNull();
        inserted.ContactPersons.Should().BeEmpty();
        inserted.PaymentCards.Should().BeEmpty();
    }

    [Fact]
    public async Task Create_WhenCardNumberIsInvalid_ThrowsBusinessLogicException()
    {
        var command = new CreateSupplierCommand(
            new SupplierData(
                "Acme",
                null,
                null,
                null,
                null,
                null,
                new List<ContactPersonData>(),
                new List<PaymentCardData> { new PaymentCardData("123", "Ann") }));
        SetupNameExists(false);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<BusinessLogicException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_WhenSameCardListedTwice_ThrowsBusinessLogicException()
    {
        var command = new CreateSupplierCommand(
            new SupplierData(
                "Acme",
                null,
                null,
                null,
                null,
                null,
                new List<ContactPersonData>(),
                new List<PaymentCardData>
                {
                    new PaymentCardData(CardA, "Ann"),
                    new PaymentCardData(CardA, "Bob")
                }));
        SetupNameExists(false);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<BusinessLogicException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_WhenSupplierIsMissing_ThrowsNotFoundException()
    {
        var command = UpdateCommand(Guid.NewGuid(), "Acme");
        _repository
            .Setup(repository => repository.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>()
            .Which.Code.Should().Be("supplierNotFound");
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_WhenNameBelongsToAnotherSupplier_ThrowsBusinessRuleException()
    {
        var stored = CreateNewSupplier("Old");
        _repository
            .Setup(repository => repository.GetByIdAsync(stored.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stored);
        SetupNameExists(true);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(UpdateCommand(stored.Id, "Acme"), CancellationToken.None).AsTask());

        exception.Should().BeOfType<ConflictException>();
        stored.Name.Should().Be("Old");
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_AppliesChanges_PreservesCreatedOn_AndSaves()
    {
        var createdOn = new DateTime(2020, 1, 2);
        var stored = new Supplier(
            Guid.NewGuid(), "Old", null, null, null, null, null, createdOn,
            new[]
            {
                new ContactPerson("Ann", null, null),
                new ContactPerson("Gone", null, null)
            },
            new[] { new PaymentCard(new CardNumber(CardA), "Ann") });
        _repository
            .Setup(repository => repository.GetByIdAsync(stored.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stored);
        SetupNameExists(false);
        var command = new UpdateSupplierCommand(
            stored.Id,
            new SupplierData(
                "Acme",
                "Street",
                "a@b.c",
                "site",
                "socks",
                "note",
                new List<ContactPersonData>
                {
                    new ContactPersonData("Ann Updated", "ann@example.com", "555"),
                    new ContactPersonData("New", null, null)
                },
                new List<PaymentCardData>
                {
                    new PaymentCardData(CardB, "Ann Updated")
                }));

        await _handler.Handle(command, CancellationToken.None);

        stored.Name.Should().Be("Acme");
        stored.Address.Should().Be("Street");
        stored.Email.Should().Be("a@b.c");
        stored.WebSite.Should().Be("site");
        stored.Service.Should().Be("socks");
        stored.Notes.Should().Be("note");
        stored.CreatedOn.Should().Be(createdOn);
        stored.ContactPersons.Select(c => c.Name).Should().Equal("Ann Updated", "New");
        stored.ContactPersons.First().Phones.Should().Be("555");
        stored.ContactPersons.Should().NotContain(c => c.Name == "Gone");
        stored.PaymentCards.Should().ContainSingle(card =>
            card.Number.Value == CardB && card.Owner == "Ann Updated");
        _repository.Verify(repository => repository.Delete(It.IsAny<Supplier>()), Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_WithEmptyChildLists_RemovesAllChildren()
    {
        var stored = new Supplier(
            Guid.NewGuid(), "Old", null, null, null, null, null, Now,
            new[] { new ContactPerson("Ann", null, null) },
            new[] { new PaymentCard(new CardNumber(CardA), "Ann") });
        _repository
            .Setup(repository => repository.GetByIdAsync(stored.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stored);
        SetupNameExists(false);

        await _handler.Handle(UpdateCommand(stored.Id, "Old"), CancellationToken.None);

        stored.ContactPersons.Should().BeEmpty();
        stored.PaymentCards.Should().BeEmpty();
    }

    [Fact]
    public async Task Delete_WhenSupplierIsMissing_ThrowsNotFoundException()
    {
        var command = new DeleteSupplierCommand(Guid.NewGuid());
        _repository
            .Setup(repository => repository.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _repository.Verify(repository => repository.Delete(It.IsAny<Supplier>()), Times.Never);
    }

    [Fact]
    public async Task Delete_DeletesSupplierAndSaves()
    {
        var supplier = CreateNewSupplier("Acme");
        _repository
            .Setup(repository => repository.GetByIdAsync(supplier.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplier);

        await _handler.Handle(new DeleteSupplierCommand(supplier.Id), CancellationToken.None);

        _repository.Verify(repository => repository.Delete(supplier), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private void SetupNameExists(bool exists)
    {
        _repository
            .Setup(repository => repository.AnyAsync(It.IsAny<Expression<Func<Supplier, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(exists);
    }

    private static Supplier CreateNewSupplier(string name) =>
        new Supplier(Guid.NewGuid(), name, null, null, null, null, null, Now, [], []);

    private static CreateSupplierCommand CreateCommand(string name) =>
        new CreateSupplierCommand(
            new SupplierData(name, null, null, null, null, null, new List<ContactPersonData>(), new List<PaymentCardData>()));

    private static UpdateSupplierCommand UpdateCommand(Guid id, string name) =>
        new UpdateSupplierCommand(
            id,
            new SupplierData(name, null, null, null, null, null, new List<ContactPersonData>(), new List<PaymentCardData>()));
}
