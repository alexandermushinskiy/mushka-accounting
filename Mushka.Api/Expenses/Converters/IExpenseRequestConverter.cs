using System;
using Mushka.Api.Expenses.Models;
using Mushka.Application.Expenses.Commands;

namespace Mushka.Api.Expenses.Converters;

public interface IExpenseRequestConverter
{
    CreateExpenseCommand ToCreateCommand(CreateExpenseRequestModel request);

    UpdateExpenseCommand ToUpdateCommand(Guid id, UpdateExpenseRequestModel request);
}
