using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Analytics.Providers;
using Mushka.Application.Analytics.Queries.GetBalance;
using Mushka.Application.Analytics.Queries.GetOrdersCount;
using Mushka.Application.Analytics.Queries.GetPopularCities;
using Mushka.Application.Analytics.Queries.GetPopularProducts;
using Mushka.Application.Analytics.Queries.GetSoldProductsCount;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Analytics.Queries;

public class AnalyticsQueryHandlerTests
{
    private readonly Mock<IOrderRepository> _orders;
    private readonly Mock<ICorporateOrderRepository> _corporateOrders;
    private readonly Mock<ISupplyRepository> _supplies;
    private readonly Mock<IExpenseRepository> _expenses;
    private readonly Mock<IProductRepository> _products;
    private readonly Mock<IDateTimeProvider> _dateTimeProvider;

    private readonly List<Product> _catalog = new List<Product>
    {
        CreateProduct("Sock", ProductType.Socks, "S-1", "M"),
        CreateProduct("Knee", ProductType.KneeHighs, "K-1", "L"),
        CreateProduct("Stocking", ProductType.Stockings, "T-1", "S"),
        CreateProduct("Box", ProductType.Packaging, "B-1", null),
        CreateProduct("Postcard", ProductType.Auxiliary, "P-1", null)
    };

    public AnalyticsQueryHandlerTests()
    {
        _orders = new Mock<IOrderRepository>();
        _corporateOrders = new Mock<ICorporateOrderRepository>();
        _supplies = new Mock<ISupplyRepository>();
        _expenses = new Mock<IExpenseRepository>();
        _products = new Mock<IProductRepository>();
        _dateTimeProvider = new Mock<IDateTimeProvider>();

        _products
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<Product, bool>> predicate, CancellationToken _) =>
                _catalog.Where(predicate.Compile()).ToList());
    }

    [Fact]
    public async Task GetBalance_SumsProfitAndExpensesAcrossAllSources()
    {
        Orders(NewOrder(1, new DateTime(2026, 1, 5), CreateOrderLine("S-1", 2, 100, 40)));
        _corporateOrders
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<CorporateOrder, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { NewCorporateOrder() });
        _supplies
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Supply, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { NewSupply(10, 5) });
        _expenses
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Expense, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new Expense(Guid.NewGuid(), DateTime.Today, ExpenseCategory.Other, "Rent", new Money(30), PaymentMethod.Cash) });

        var actual = await new GetBalanceQueryHandler(_orders.Object, _corporateOrders.Object, _supplies.Object, _expenses.Object)
            .Handle(new GetBalanceQuery(), CancellationToken.None);

        var corporate = NewCorporateOrder();
        actual.Profit.Should().Be(Convert.ToInt32(120m + corporate.Profit));
        actual.Expense.Should().Be(50 + 30);
    }

    [Fact]
    public async Task GetPopularProducts_ReturnsOnlyTrackedTypesAboveThreshold_OrderedByQuantity()
    {
        Orders(
            NewOrder(1, new DateTime(2026, 1, 5), CreateOrderLine("S-1", 10, 10, 5), CreateOrderLine("K-1", 30, 10, 5), CreateOrderLine("B-1", 100, 1, 1)),
            NewOrder(2, new DateTime(2026, 1, 6), CreateOrderLine("S-1", 10, 10, 5), CreateOrderLine("T-1", 15, 10, 5)));

        var actual = await new GetPopularProductsQueryHandler(_orders.Object, new AnalyticsCatalogProvider(_products.Object))
            .Handle(new GetPopularProductsQuery(Popularity.Popular), CancellationToken.None);

        actual.Select(product => (product.VendorCode, product.Quantity)).Should()
            .Equal(("K-1", 30), ("S-1", 20));
        actual.First().Should().BeEquivalentTo(new PopularProductReadModel("Knee", "L", "K-1", 30));
    }

    [Fact]
    public async Task GetPopularProducts_WhenUnpopular_ReturnsLowestSellersAboveThreshold_Ascending()
    {
        Orders(NewOrder(1, new DateTime(2026, 1, 5), CreateOrderLine("S-1", 40, 10, 5), CreateOrderLine("K-1", 16, 10, 5), CreateOrderLine("T-1", 15, 10, 5)));

        var actual = await new GetPopularProductsQueryHandler(_orders.Object, new AnalyticsCatalogProvider(_products.Object))
            .Handle(new GetPopularProductsQuery(Popularity.Unpopular), CancellationToken.None);

        actual.Select(product => product.VendorCode).Should().Equal("K-1", "S-1");
    }

    [Fact]
    public async Task GetPopularProducts_ReturnsAtMostSeven()
    {
        for (var i = 0; i < 9; i++)
        {
            _catalog.Add(CreateProduct("P" + i, ProductType.Socks, "X-" + i, "M"));
        }

        Orders(NewOrder(1, new DateTime(2026, 1, 5), Enumerable.Range(0, 9).Select(i => CreateOrderLine("X-" + i, 20 + i, 1, 1)).ToArray()));

        var actual = await new GetPopularProductsQueryHandler(_orders.Object, new AnalyticsCatalogProvider(_products.Object))
            .Handle(new GetPopularProductsQuery(Popularity.Popular), CancellationToken.None);

        actual.Should().HaveCount(7);
        actual.First().VendorCode.Should().Be("X-8");
    }

    [Fact]
    public async Task GetPopularCities_GroupsByCity_IgnoresOrdersWithoutCity()
    {
        Orders(
            NewDeliveryAddressOrder(1, new DateTime(2026, 1, 1), new DeliveryAddress("Kyiv", "Kyivska"), CreateOrderLine("S-1", 1, 1, 1)),
            NewDeliveryAddressOrder(2, new DateTime(2026, 1, 2), new DeliveryAddress("Kyiv", "Kyivska"), CreateOrderLine("S-1", 1, 1, 1)),
            NewDeliveryAddressOrder(3, new DateTime(2026, 1, 3), new DeliveryAddress("Lviv", "Lvivska"), CreateOrderLine("S-1", 1, 1, 1)),
            NewDeliveryAddressOrder(4, new DateTime(2026, 1, 4), null, CreateOrderLine("S-1", 1, 1, 1)));

        var actual = await new GetPopularCitiesQueryHandler(_orders.Object)
            .Handle(new GetPopularCitiesQuery(), CancellationToken.None);

        actual.Select(city => (city.City, city.Quantity)).Should().Equal(("Kyiv", 2), ("Lviv", 1));
    }

    [Fact]
    public async Task GetOrdersCount_UsesFirstDayOfThePeriodWindow_AndGroupsByMonth()
    {
        _dateTimeProvider.Setup(provider => provider.GetNow()).Returns(new DateTime(2026, 11, 15));
        Orders(
            NewOrder(1, new DateTime(2026, 8, 20), CreateOrderLine("S-1", 1, 1, 1)),
            NewOrder(2, new DateTime(2026, 10, 3), CreateOrderLine("S-1", 1, 1, 1)),
            NewOrder(3, new DateTime(2026, 9, 10), CreateOrderLine("S-1", 1, 1, 1)),
            NewOrder(4, new DateTime(2026, 10, 9), CreateOrderLine("S-1", 1, 1, 1)));

        var actual = await new GetOrdersCountQueryHandler(_orders.Object, _dateTimeProvider.Object, new AnalyticsPeriodProvider())
            .Handle(new GetOrdersCountQuery(3), CancellationToken.None);

        actual.Select(item => (item.CreatedOn, item.Quantity)).Should()
            .Equal((new DateTime(2026, 9, 1), 1), (new DateTime(2026, 10, 1), 2));
    }

    [Fact]
    public async Task GetSoldProductsCount_CountsOnlyTrackedTypes_AndKeepsMonthsWithoutThem()
    {
        _dateTimeProvider.Setup(provider => provider.GetNow()).Returns(new DateTime(2026, 11, 15));
        Orders(
            NewOrder(1, new DateTime(2026, 10, 3), CreateOrderLine("S-1", 3, 1, 1), CreateOrderLine("K-1", 2, 1, 1), CreateOrderLine("B-1", 50, 1, 1)),
            NewOrder(2, new DateTime(2026, 11, 3), CreateOrderLine("P-1", 5, 1, 1)),
            NewOrder(3, new DateTime(2026, 11, 4), CreateOrderLine("T-1", 4, 1, 1)));

        var actual = await new GetSoldProductsCountQueryHandler(
                _orders.Object, new AnalyticsCatalogProvider(_products.Object), _dateTimeProvider.Object, new AnalyticsPeriodProvider())
            .Handle(new GetSoldProductsCountQuery(2), CancellationToken.None);

        actual.Select(item => (item.CreatedOn, item.Quantity)).Should()
            .Equal((new DateTime(2026, 10, 1), 5), (new DateTime(2026, 11, 1), 4));
    }

    private void Orders(params Order[] orders) =>
        _orders
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<Order, bool>> predicate, CancellationToken _) =>
                orders.Where((predicate ?? (order => true)).Compile()).ToList());

    private static Order NewOrder(int number, DateTime date, params OrderLine[] lines) =>
        NewDeliveryAddressOrder(number, date, new DeliveryAddress("Kyiv", "Kyivska"), lines);

    private static Order NewDeliveryAddressOrder(int number, DateTime date, DeliveryAddress? address, params OrderLine[] lines) =>
        new Order(
            Guid.NewGuid(), new OrderNumber("o-" + number), new CustomerInfo(new PersonName("Ann", "Smith"), new PhoneNumber("0501234567")), OrderType.Retail, date,
            PaymentMethod.Cash, lines.ToList(), null, address);

    private static OrderLine CreateOrderLine(string sku, int quantity, decimal unitPrice, decimal costPrice) =>
        new OrderLine(new Sku(sku), new Quantity(quantity), new Money(unitPrice), new Money(costPrice));

    private static Product CreateProduct(string name, ProductType type, string sku, string? size)
    {
        var product = TestProducts.Create(name, type, Guid.NewGuid(), new Sku(sku), Product.IsHosiery(type) ? new HosieryVariantDetails(new Size(size!)) : null, new Money(10));
        return product;
    }

    private static CorporateOrder NewCorporateOrder() =>
        new CorporateOrder(
            Guid.NewGuid(), new OrderNumber("c-1"), new DateTime(2026, 1, 1),
            new CorporateClient("Acme", null, null, null), PaymentMethod.Cash,
            new[] { new CorporateOrderLineDraft("Custom", new Quantity(2), new Money(100), new Money(40)) });

    private static Supply NewSupply(decimal unitPrice, int quantity) =>
        new Supply(
            Guid.NewGuid(), Guid.NewGuid(), null, new DateTime(2026, 1, 1), new DateTime(2026, 1, 2), PaymentMethod.Cash,
            new[] { new SupplyLine(new Sku("S-1"), new Quantity(quantity), new Money(unitPrice), new Money(unitPrice)) });
}
