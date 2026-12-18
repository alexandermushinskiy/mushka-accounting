using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Mushka.Api.Expenses.Models;
using Mushka.Api.Expenses.Converters;
using Mushka.Application.Expenses.Commands;
using Mushka.Application.Expenses.Queries.GetExpenseDetails;
using Mushka.Application.Expenses.Queries.GetExpenses;
using Mushka.Api.Common;

namespace Mushka.Api.Expenses;

[Route("api/v1/expenses")]
public class ExpensesController : ApiControllerBase
{
    private readonly IExpenseRequestConverter _expenseRequestConverter;

    public ExpensesController(ISender sender, IExpenseRequestConverter expenseRequestConverter)
        : base(sender)
    {
        _expenseRequestConverter = expenseRequestConverter;
    }

    [HttpGet]
    public async Task<IActionResult> Search(CancellationToken cancellationToken)
    {
        var expenses = await sender.Send(new GetExpensesQuery(), cancellationToken);
        return Ok(expenses);
    }

    [HttpGet("{id:guid}/details")]
    public async Task<IActionResult> Describe(Guid id, CancellationToken cancellationToken)
    {
        var expense = await sender.Send(new GetExpenseDetailsQuery(id), cancellationToken);
        return Ok(expense);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateExpenseRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_expenseRequestConverter.ToCreateCommand(request), cancellationToken);
        return Ok();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Put(Guid id, [FromBody] UpdateExpenseRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_expenseRequestConverter.ToUpdateCommand(id, request), cancellationToken);
        return Ok();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteExpenseCommand(id), cancellationToken);
        return Ok();
    }
}
