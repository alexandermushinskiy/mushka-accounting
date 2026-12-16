using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Customers.Queries.GetCustomersByName;
using Mushka.Domain.Sales.Orders;
using Xunit;

namespace Mushka.Application.Tests.Customers.Queries;

public class GetCustomersByNameQueryHandlerTests
{
    [Fact]
    public async Task Handle_PassesNameToRepository_AndMapsCustomers()
    {
        var customers = new List<CustomerInfo>
        {
            new CustomerInfo(new PersonName("Ann", "Lee"), new PhoneNumber("0501234567"), new EmailAddress("Ann@example.com"))
        };
        var repository = new Mock<IOrderRepository>();
        repository
            .Setup(mock => mock.GetByNameAsync("Ann", It.IsAny<CancellationToken>()))
            .ReturnsAsync(customers);
        var handler = new GetCustomersByNameQueryHandler(repository.Object);

        var actual = await handler.Handle(new GetCustomersByNameQuery("Ann"), CancellationToken.None);

        actual.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            FirstName = "Ann",
            LastName = "Lee",
            Email = "ann@example.com",
            Phone = "+380501234567"
        });
        repository.Verify(mock => mock.GetByNameAsync("Ann", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CustomerWithoutEmail_MapsNullEmail()
    {
        var repository = new Mock<IOrderRepository>();
        repository
            .Setup(mock => mock.GetByNameAsync("Ann", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CustomerInfo>
            {
                new CustomerInfo(new PersonName("Ann", "Lee"), new PhoneNumber("0501234567"), null)
            });
        var handler = new GetCustomersByNameQueryHandler(repository.Object);

        var actual = await handler.Handle(new GetCustomersByNameQuery("Ann"), CancellationToken.None);

        actual.Should().ContainSingle().Which.Email.Should().BeNull();
    }
}
