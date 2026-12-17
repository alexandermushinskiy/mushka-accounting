using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Supplies.Converters;
using Mushka.Application.Supplies.Queries.GetSupplies;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Supplies.Queries;

public class GetSuppliesQueryHandlerTests
{
    private readonly Supplier _acme = new Supplier(Guid.NewGuid(), "Acme", null, null, null, null, null, DateTime.UtcNow, [], []);
    private readonly Supplier _beta = new Supplier(Guid.NewGuid(), "Beta", null, null, null, null, null, DateTime.UtcNow, [], []);
    private readonly Product _product = TestProducts.Create("Socks", ProductType.Socks, new Sku("SK-1"), new HosieryVariantDetails(new Size("M")), new Money(4));
    private readonly Supply _acmeSocks;
    private readonly Supply _betaHats;

    private readonly GetSuppliesQueryHandler _handler;

    public GetSuppliesQueryHandlerTests()
    {
        _acmeSocks = NewSupply(_acme.Id, "socks", "SK-1", 2, new DateTime(2024, 2, 1));
        _betaHats = NewSupply(_beta.Id, "hats", "HT-1", 3, new DateTime(2024, 1, 1));

        var supplyRepository = new Mock<ISupplyRepository>();
        supplyRepository
            .Setup(mock => mock.GetListAsync(It.IsAny<Expression<Func<Supply, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { _betaHats, _acmeSocks });
        var supplierRepository = new Mock<ISupplierRepository>();
        supplierRepository
            .Setup(mock => mock.GetListAsync(It.IsAny<Expression<Func<Supplier, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { _acme, _beta });
        var productRepository = new Mock<IProductRepository>();
        productRepository
            .Setup(mock => mock.GetByIdAsync(_product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_product);

        _handler = new GetSuppliesQueryHandler(
            supplyRepository.Object,
            supplierRepository.Object,
            productRepository.Object,
            new SupplierListItemConverter());
    }

    [Fact]
    public async Task Handle_WithoutFilter_ReturnsAllOrderedBySupplierName()
    {
        var actual = await _handler.Handle(new GetSuppliesQuery(null, null), CancellationToken.None);

        actual.Should().HaveCount(2);
        actual.Select(item => item.SupplierName).Should().Equal("Acme", "Beta");
    }

    [Fact]
    public async Task Handle_FiltersBySupplierNameOrDescription()
    {
        var byName = await _handler.Handle(new GetSuppliesQuery("acm", null), CancellationToken.None);
        var byDescription = await _handler.Handle(new GetSuppliesQuery("HATS", null), CancellationToken.None);

        byName.Should().ContainSingle().Which.Id.Should().Be(_acmeSocks.Id);
        byDescription.Should().ContainSingle().Which.Id.Should().Be(_betaHats.Id);
    }

    [Fact]
    public async Task Handle_FiltersByProductThroughItsSkus_AndMapsItem()
    {
        var actual = await _handler.Handle(new GetSuppliesQuery(null, _product.Id), CancellationToken.None);

        var item = actual.Should().ContainSingle().Subject;
        item.Id.Should().Be(_acmeSocks.Id);
        item.Description.Should().Be("socks");
        item.SupplierName.Should().Be("Acme");
        item.ProductsAmount.Should().Be(2);
        item.Cost.Should().Be(8);
        item.TotalCost.Should().Be(8);
    }

    [Fact]
    public async Task Handle_WhenProductIsUnknown_ReturnsNothing()
    {
        var actual = await _handler.Handle(new GetSuppliesQuery(null, Guid.NewGuid()), CancellationToken.None);

        actual.Should().BeEmpty();
    }

    private static Supply NewSupply(Guid supplierId, string description, string sku, int quantity, DateTime requestDate) =>
        new Supply(
            Guid.NewGuid(),
            supplierId,
            description,
            requestDate,
            requestDate,
            PaymentMethod.Cash,
            new[] { new SupplyLine(new Sku(sku), new Quantity(quantity), new Money(4), new Money(5)) });
}
