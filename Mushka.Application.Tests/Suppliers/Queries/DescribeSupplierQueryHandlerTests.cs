using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Exceptions;
using Mushka.Application.Suppliers.Converters;
using Mushka.Application.Suppliers.Queries.Describe;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;
using Xunit;

namespace Mushka.Application.Tests.Suppliers.Queries;

public class DescribeSupplierQueryHandlerTests
{
    private readonly Mock<ISupplierRepository> _repository;
    private readonly Mock<ISupplyRepository> _supplyRepository;
    private readonly Mock<ISupplierDetailsConverter> _converter;
    private readonly GetSupplierDetailsQueryHandler _handler;

    public DescribeSupplierQueryHandlerTests()
    {
        _repository = new Mock<ISupplierRepository>();
        _supplyRepository = new Mock<ISupplyRepository>();
        _converter = new Mock<ISupplierDetailsConverter>();
        _handler = new GetSupplierDetailsQueryHandler(
            _repository.Object,
            _supplyRepository.Object,
            _converter.Object);
    }

    [Fact]
    public async Task Handle_WhenSupplierIsMissing_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _repository
            .Setup(repository => repository.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(new GetSupplierDetailsQuery(id), CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
    }

    [Fact]
    public async Task Handle_ReturnsConvertedReadModelWithSuppliesCount()
    {
        var supplier = new Supplier(Guid.NewGuid(), "Acme", null, null, null, null, null, DateTime.UtcNow, [], []);
        var readModel = new SupplierDetailsReadModel(Guid.NewGuid(), "Acme", null, null, null, null, null, 0, [], []);
        _repository
            .Setup(repository => repository.GetByIdAsync(supplier.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplier);
        _supplyRepository
            .Setup(repository => repository.GetCountAsync(It.IsAny<Expression<Func<Supply, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(4);
        _converter.Setup(converter => converter.ToReadModel(supplier, 4)).Returns(readModel);

        var actual = await _handler.Handle(new GetSupplierDetailsQuery(supplier.Id), CancellationToken.None);

        actual.Should().BeSameAs(readModel);
    }
}
