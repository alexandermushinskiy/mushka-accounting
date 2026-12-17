using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Exhibitions.Queries.GetExhibitions;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Exhibitions.Queries;

public class GetExhibitionsQueryHandlerTests
{
    private readonly Mock<IExhibitionRepository> _repository;
    private readonly GetExhibitionsQueryHandler _handler;

    public GetExhibitionsQueryHandlerTests()
    {
        _repository = new Mock<IExhibitionRepository>();
        _handler = new GetExhibitionsQueryHandler(_repository.Object);
    }

    [Fact]
    public async Task Handle_ReturnsExhibitionsInRepositoryOrder()
    {
        var exhibitions = new[] { NewExhibition("Beta", 2), NewExhibition("Alpha", 1) };
        _repository
            .Setup(mock => mock.GetListAsync(It.IsAny<Expression<Func<Exhibition, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(exhibitions);

        var actual = await _handler.Handle(new GetExhibitionsQuery(), CancellationToken.None);

        actual.Select(item => item.Name).Should().Equal("Beta", "Alpha");
        actual.Select(item => item.ProductsCount).Should().Equal(2, 1);
        actual.Select(item => item.ParticipationCost).Should().Equal(10m, 10m);
    }

    private static Exhibition NewExhibition(string name, int quantity) =>
        new Exhibition(
            Guid.NewGuid(),
            name,
            new DateOnly(2024, 6, 1),
            new DateOnly(2024, 6, 3),
            "Kyiv",
            new List<ExhibitionLine> { new ExhibitionLine(new Sku("SKU"), new Quantity(quantity), new Money(5), new Money(5)) },
            new Payment(new Money(10), PaymentMethod.Cash));
}