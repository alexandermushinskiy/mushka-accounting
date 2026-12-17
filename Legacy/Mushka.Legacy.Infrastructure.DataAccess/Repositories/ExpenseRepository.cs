using Mushka.Legacy.Domain.Entities;
using Mushka.Legacy.Domain.Extensibility.Repositories;
using Mushka.Legacy.Infrastructure.DataAccess.Database;

namespace Mushka.Legacy.Infrastructure.DataAccess.Repositories
{
    internal class ExpenseRepository : RepositoryBase<Expense>, IExpenseRepository
    {
        public ExpenseRepository(MushkaDbContext context) : base(context)
        {
        }
    }
}