using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Exceptions;
using Mushka.Application.Exhibitions.Converters;
using Mushka.Application.Exhibitions.Queries.GetExhibitionDetails;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Exhibitions.Queries;

public class GetExhibitionDetailsQueryHandlerTests
{
    private readonly Mock<IExhibitionRepository> _exhibitionRepository;
    private readonly Mock<IProductRepository> _productRepository;
    private readonly Mock<IExhibitionDetailsConverter> _converter;
    private readonly GetExhibitionDetailsQueryHandler _handler;

    public GetExhibitionDetailsQueryHandlerTests()
    {
        _exhibitionRepository = new Mock<IExhibitionRepository>();
        _productRepository = new Mock<IProductRepository>();
        _converter = new Mock<IExhibitionDetailsConverter>();

        _handler = new GetExhibitionDetailsQueryHandler(
            _exhibitionRepository.Object,
            _productRepository.Object,
            _converter.Object);
    }

    [Fact]
    public async Task Handle_WhenExhibitionIsMissing_ThrowsEntityNotFoundException()
    {
        var id = Guid.NewGuid();
        _exhibitionRepository
            .Setup(repository => repository.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(new GetExhibitionDetailsQuery(id), CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
    }

    [Fact]
    public async Task Handle_ReturnsConvertedReadModel_BuiltFromExhibitionAndItsProducts()
    {
        var exhibition = new Exhibition(
            Guid.NewGuid(),
            "Fair",
            new DateOnly(2024, 6, 1),
            new DateOnly(2024, 6, 3),
            "Kyiv",
            new List<ExhibitionLine> { new ExhibitionLine(new Sku("SK-1"), new Quantity(1), new Money(5), new Money(5)) });
        var products = new List<Product>();
        var readModel = new ExhibitionDetailsReadModel(
            exhibition.Id, "Fair", new DateOnly(2024, 6, 1), new DateOnly(2024, 6, 3), "Kyiv", null, null, null, 0m, null,
            new List<ExhibitionLineReadModel>());
        _exhibitionRepository
            .Setup(repository => repository.GetByIdAsync(exhibition.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(exhibition);
        _productRepository
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);
        _converter.Setup(converter => converter.ToReadModel(exhibition, products)).Returns(readModel);

        var actual = await _handler.Handle(new GetExhibitionDetailsQuery(exhibition.Id), CancellationToken.None);

        actual.Should().BeSameAs(readModel);
    }
}