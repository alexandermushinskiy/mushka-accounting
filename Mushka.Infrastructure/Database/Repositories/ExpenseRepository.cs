using Mushka.Domain.Finance.Expenses;

namespace Mushka.Infrastructure.Database.Repositories;

internal class ExpenseRepository : GenericRepository<Expense>, IExpenseRepository
{
    public ExpenseRepository(MushkaDbContext dbContext)
        : base(dbContext)
    {
    }
}
