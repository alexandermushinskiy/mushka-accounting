using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Application.Exhibitions.Commands;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Exhibitions.Commands;

public class ExhibitionCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IExhibitionRepository> _exhibitionRepository;
    private readonly Mock<IGuidProvider> _guidProvider;
    private readonly ExhibitionCommandHandler _handler;

    public ExhibitionCommandHandlerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _exhibitionRepository = new Mock<IExhibitionRepository>();
        _guidProvider = new Mock<IGuidProvider>();

        _unitOfWork
            .Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _guidProvider.Setup(provider => provider.NewGuid()).Returns(Guid.NewGuid);
        _handler = new ExhibitionCommandHandler(
            _unitOfWork.Object,
            _exhibitionRepository.Object,
            _guidProvider.Object);
    }

    [Fact]
    public async Task Create_InsertsExhibitionWithSkuLines_AndSaves()
    {
        var command = CreateCommand("sku-1", 10);
        Exhibition inserted = null!;
        _exhibitionRepository
            .Setup(repository => repository.InsertAsync(It.IsAny<Exhibition>(), It.IsAny<CancellationToken>()))
            .Callback<Exhibition, CancellationToken>((exhibition, _) => inserted = exhibition)
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        inserted.Should().NotBeNull();
        inserted.Name.Should().Be("Fair");
        inserted.ParticipationCost?.Sum.Value.Should().Be(1);
        inserted.AccommodationCost.Should().BeNull();
        inserted.Lines.Should().ContainSingle()
            .Which.Should().Match<ExhibitionLine>(line => line.Sku.Value == "SKU-1" && line.Quantity.Value == 10);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_WhenExhibitionIsMissing_ThrowsNotFoundException()
    {
        var command = UpdateCommand(Guid.NewGuid(), "SKU-1", 1);
        _exhibitionRepository
            .Setup(repository => repository.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_AppliesChangesToExhibition_AndSaves()
    {
        var exhibition = NewExhibition();
        var command = UpdateCommand(exhibition.Id, "SKU-2", 5);
        SetupExhibition(exhibition);

        await _handler.Handle(command, CancellationToken.None);

        exhibition.Name.Should().Be("Fair");
        exhibition.Lines.Should().ContainSingle()
            .Which.Should().Match<ExhibitionLine>(line => line.Sku.Value == "SKU-2" && line.Quantity.Value == 5);
        exhibition.DomainEvents.Should().NotBeEmpty();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_WhenExhibitionIsMissing_ThrowsNotFoundException()
    {
        var command = new DeleteExhibitionCommand(Guid.NewGuid());
        _exhibitionRepository
            .Setup(repository => repository.GetByIdAsync(command.ExhibitionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _exhibitionRepository.Verify(repository => repository.Delete(It.IsAny<Exhibition>()), Times.Never);
    }

    [Fact]
    public async Task Delete_RaisesDeletedEvent_DeletesExhibition_AndSaves()
    {
        var exhibition = NewExhibition();
        exhibition.ClearDomainEvents();
        SetupExhibition(exhibition);

        await _handler.Handle(new DeleteExhibitionCommand(exhibition.Id), CancellationToken.None);

        exhibition.DomainEvents.Should().ContainSingle();
        _exhibitionRepository.Verify(repository => repository.Delete(exhibition), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private void SetupExhibition(Exhibition exhibition) =>
        _exhibitionRepository
            .Setup(repository => repository.GetByIdAsync(exhibition.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(exhibition);

    private static Exhibition NewExhibition() =>
        new Exhibition(
            Guid.NewGuid(),
            "Old",
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 2),
            "Lviv",
            new List<ExhibitionLine>
            {
                new ExhibitionLine(new Sku("OLD"), new Quantity(1), new Money(1), new Money(1))
            });

    private static CreateExhibitionCommand CreateCommand(string sku, int quantity) =>
        new CreateExhibitionCommand(SampleData(sku, quantity));

    private static UpdateExhibitionCommand UpdateCommand(Guid id, string sku, int quantity) =>
        new UpdateExhibitionCommand(id, SampleData(sku, quantity));

    private static ExhibitionDetails SampleData(string sku = "SKU-1", int quantity = 1) =>
        new ExhibitionDetails(
            "Fair",
            new DateOnly(2024, 6, 1),
            new DateOnly(2024, 6, 3),
            "Kyiv",
            new PaymentData(1, PaymentMethod.Cash),
            null,
            null,
            -1,
            null,
            new List<ExhibitionLineData> { new ExhibitionLineData(sku, quantity, 1, 1) });
}