using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Suppliers.Queries.GetSuppliers;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;
using Xunit;

namespace Mushka.Application.Tests.Suppliers.Queries;

public class GetSuppliersQueryHandlerTests
{
    private readonly Mock<ISupplierRepository> _supplierRepository;
    private readonly Mock<ISupplyRepository> _supplyRepository;
    private readonly GetSuppliersQueryHandler _handler;

    public GetSuppliersQueryHandlerTests()
    {
        _supplierRepository = new Mock<ISupplierRepository>();
        _supplyRepository = new Mock<ISupplyRepository>();
        _handler = new GetSuppliersQueryHandler(
            _supplierRepository.Object,
            _supplyRepository.Object);
    }

    [Fact]
    public async Task Handle_OrdersSuppliersByName_AndCountsSuppliesPerSupplier()
    {
        var beta = new Supplier(Guid.NewGuid(), "Beta", null, null, null, null, null, DateTime.UtcNow, [], []);
        var alpha = new Supplier(Guid.NewGuid(), "Alpha", null, null, null, null, null, DateTime.UtcNow, [], []);
        _supplierRepository
            .Setup(mock => mock.GetListAsync(It.IsAny<Expression<Func<Supplier, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { beta, alpha });
        _supplyRepository
            .Setup(mock => mock.GetCountAsync(It.IsAny<Expression<Func<Supply, bool>>>(), It.IsAny<CancellationToken>()))
            .Returns((Expression<Func<Supply, bool>> predicate, CancellationToken _) =>
                Task.FromResult(CountFor(predicate, alpha.Id, 3)));
        

        var actual = await _handler.Handle(new GetSuppliersQuery(), CancellationToken.None);

        actual.Should().HaveCount(2);
        actual.Select(item => item.Name).Should().Equal("Alpha", "Beta");
        actual.Select(item => item.SuppliesCount).Should().Equal(3, 0);
    }

    // Evaluates "supply.SupplierId == X" against a fake supply to find which supplier is being counted.
    private static int CountFor(Expression<Func<Supply, bool>> predicate, Guid supplierWithSupplies, int count)
    {
        var supplierId = (Guid)Expression.Lambda(((BinaryExpression)predicate.Body).Right).Compile().DynamicInvoke()!;
        return supplierId == supplierWithSupplies ? count : 0;
    }
}
