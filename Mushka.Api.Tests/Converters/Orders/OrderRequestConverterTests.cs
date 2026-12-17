using System;
using FluentAssertions;
using Mushka.Api.ClientModels.Order;
using Mushka.Api.Converters.Orders;
using Xunit;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Api.Tests.Converters.Orders;

public class OrderRequestConverterTests
{
    private readonly OrderRequestConverter _converter = new OrderRequestConverter();

    [Fact]
    public void ToGetOrdersQuery_MapsFiltersAndNavigation()
    {
        var from = new DateTime(2024, 1, 1);
        var to = new DateTime(2024, 1, 31);
        var request = new GetOrderRequestModel
        {
            CustomerName = "Ann",
            OrderDateFrom = from,
            OrderDateTo = to,
            Page = 1,
            PageSize = 20,
            SortBy = "orderDate",
            SortDirection = SortDirection.Asc
        };

        var query = _converter.ToGetOrdersQuery(request);

        query.CustomerName.Should().Be("Ann");
        query.OrderDateFrom.Should().Be(from);
        query.OrderDateTo.Should().Be(to);
        query.CurrentPage.Should().Be(1);
        query.PageSize.Should().Be(20);
        query.SortKey.Should().Be("orderDate");
        query.SortOrder.Should().Be("asc");
    }

    [Fact]
    public void ToGetOrdersQuery_WhenFiltersAreMissing_LeavesFiltersEmpty()
    {
        var request = new GetOrderRequestModel { Page = 0, PageSize = 10 };

        var query = _converter.ToGetOrdersQuery(request);

        query.CustomerName.Should().BeNull();
        query.OrderDateFrom.Should().BeNull();
        query.OrderDateTo.Should().BeNull();
        query.PageSize.Should().Be(10);
        query.SortOrder.Should().Be("desc");
    }
    [Fact]
    public void ToCreateCommand_MapsRequest()
    {
        var sku = "SKU-1";
        var orderDate = new DateTime(2024, 3, 1);
        var request = Request(orderDate, sku);

        var command = _converter.ToCreateCommand(request);

        command.Order.Number.Should().Be("O-1");
        command.Order.OrderDate.Should().Be(orderDate);
        command.Order.PaymentMethod.Should().Be(PaymentMethod.Cash);
        command.Order.Discount.Should().Be(5);
        command.Order.Region.Should().Be("Kyivska");
        command.Order.City.Should().Be("Kyiv");
        command.Order.IsWholesale.Should().BeTrue();
        command.Order.Notes.Should().Be("note");
        command.Order.Customer.FirstName.Should().Be("Ann");
        command.Order.Customer.LastName.Should().Be("Smith");
        command.Order.Customer.Phone.Should().Be("123");
        command.Order.Customer.Email.Should().Be("ann@example.com");
        command.Order.Lines.Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new { Sku = sku, Quantity = 2, UnitPrice = 40m, CostPrice = 15m });
    }

    [Fact]
    public void ToUpdateCommand_UsesRouteId_AndMapsRequest()
    {
        var id = Guid.NewGuid();
        var request = Request(new DateTime(2024, 4, 2), "SKU-2");

        var command = _converter.ToUpdateCommand(id, request);

        command.Id.Should().Be(id);
        command.Order.Number.Should().Be("O-1");
        command.Order.Lines.Should().ContainSingle();
    }

    [Fact]
    public void ToCreateCommand_WhenProductsAreNull_ReturnsEmptyProducts()
    {
        var request = new OrderRequestModel
        {
            Number = "O-1",
            Customer = new OrderCustomerRequestModel { FirstName = "Ann", LastName = "Smith", Phone = "123" }
        };

        var command = _converter.ToCreateCommand(request);

        command.Order.Lines.Should().BeEmpty();
    }

    private static OrderRequestModel Request(DateTime orderDate, string sku) =>
        new OrderRequestModel
        {
            Number = "O-1",
            OrderDate = orderDate,
            CostMethod = PaymentMethod.Cash,
            Discount = 5,
            Region = "Kyivska",
            City = "Kyiv",
            IsWholesale = true,
            Notes = "note",
            Customer = new OrderCustomerRequestModel
            {
                FirstName = "Ann",
                LastName = "Smith",
                Phone = "123",
                Email = "ann@example.com"
            },
            Products = new[]
            {
                new OrderProductRequestModel
                {
                    Sku = sku,
                    Quantity = 2,
                    UnitPrice = 40,
                    CostPrice = 15
                }
            }
        };
}


