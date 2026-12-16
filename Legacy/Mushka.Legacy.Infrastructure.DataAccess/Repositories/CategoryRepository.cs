using Mushka.Legacy.Domain.Entities;
using Mushka.Legacy.Domain.Extensibility.Repositories;
using Mushka.Legacy.Infrastructure.DataAccess.Database;

namespace Mushka.Legacy.Infrastructure.DataAccess.Repositories
{
    internal class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
    {
        public CategoryRepository(MushkaDbContext context) : base(context)
        {
        }
    }
}