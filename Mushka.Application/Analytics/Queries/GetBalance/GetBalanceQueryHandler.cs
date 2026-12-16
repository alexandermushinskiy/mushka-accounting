using System;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using Mediator;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;

namespace Mushka.Application.Analytics.Queries.GetBalance;

public sealed class GetBalanceQueryHandler : IQueryHandler<GetBalanceQuery, BalanceReadModel>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICorporateOrderRepository _corporateOrderRepository;
    private readonly ISupplyRepository _supplyRepository;
    private readonly IExpenseRepository _expenseRepository;

    public GetBalanceQueryHandler(
        IOrderRepository orderRepository,
        ICorporateOrderRepository corporateOrderRepository,
        ISupplyRepository supplyRepository,
        IExpenseRepository expenseRepository)
    {
        _orderRepository = orderRepository;
        _corporateOrderRepository = corporateOrderRepository;
        _supplyRepository = supplyRepository;
        _expenseRepository = expenseRepository;
    }

    public async ValueTask<BalanceReadModel> Handle(GetBalanceQuery query, CancellationToken cancellationToken)
    {
        // TODO: For all time or for specific (1 year, 2 years) or get period from frontend?
        var orders = await _orderRepository.GetListAsync(cancellationToken: cancellationToken);
        var corporateOrders = await _corporateOrderRepository.GetListAsync(cancellationToken: cancellationToken);
        var supplies = await _supplyRepository.GetListAsync(cancellationToken: cancellationToken);
        var expenses = await _expenseRepository.GetListAsync(cancellationToken: cancellationToken);

        var profit = orders.Sum(order => order.Profit) + corporateOrders.Sum(order => order.Profit);
        var expense = supplies.Sum(supply => supply.TotalCost.Value) + expenses.Sum(item => item.Amount.Value);

        var data = new BalanceReadModel(Convert.ToInt32(expense), Convert.ToInt32(profit));
        return data;
    }
}
