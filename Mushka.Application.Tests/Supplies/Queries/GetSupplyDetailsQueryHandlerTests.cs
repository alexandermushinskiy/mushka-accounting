using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Exceptions;
using Mushka.Application.Supplies.Converters;
using Mushka.Application.Supplies.Queries.GetSupplyDetails;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Supplies.Queries;

public class GetSupplyDetailsQueryHandlerTests
{
    private readonly Mock<ISupplyRepository> _supplyRepository;
    private readonly Mock<ISupplierRepository> _supplierRepository;
    private readonly Mock<IProductRepository> _productRepository;
    private readonly Mock<ISupplyDetailsConverter> _converter;
    private readonly GetSupplyDetailsQueryHandler _handler;

    public GetSupplyDetailsQueryHandlerTests()
    {
        _supplyRepository = new Mock<ISupplyRepository>();
        _supplierRepository = new Mock<ISupplierRepository>();
        _productRepository = new Mock<IProductRepository>();
        _converter = new Mock<ISupplyDetailsConverter>();
        _handler = new GetSupplyDetailsQueryHandler(
            _supplyRepository.Object,
            _supplierRepository.Object,
            _productRepository.Object,
            _converter.Object);
    }

    [Fact]
    public async Task Handle_WhenSupplyIsMissing_ThrowsEntityNotFoundException()
    {
        var id = Guid.NewGuid();
        _supplyRepository
            .Setup(repository => repository.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(new GetSupplyDetailsQuery(id), CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
    }

    [Fact]
    public async Task Handle_ReturnsConvertedReadModel()
    {
        var supply = new Supply(
            Guid.NewGuid(),
            Guid.NewGuid(),
            null,
            DateTime.UtcNow,
            DateTime.UtcNow,
            PaymentMethod.Cash,
            new[] { new SupplyLine(new Sku("SK-1"), new Quantity(1), new Money(4), new Money(5)) });
        var supplier = new Supplier(supply.SupplierId, "Acme", null, null, null, null, null, DateTime.UtcNow, [], []);
        var products = new List<Product>();
        var readModel = new SupplyDetailsReadModel(
            supply.Id, supply.RequestDate, supply.ReceivedDate, null,
            4, PaymentMethod.Cash, null, null, null, null, 0, 4, 1, null, new SupplierInfoReadModel(supplier.Id, supplier.Name), []);
        _supplyRepository
            .Setup(repository => repository.GetByIdAsync(supply.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(supply);
        _supplierRepository
            .Setup(repository => repository.GetByIdAsync(supply.SupplierId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplier);
        _productRepository
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);
        _converter.Setup(converter => converter.ToReadModel(supply, supplier, products)).Returns(readModel);

        var actual = await _handler.Handle(new GetSupplyDetailsQuery(supply.Id), CancellationToken.None);

        actual.Should().BeSameAs(readModel);
    }
}
