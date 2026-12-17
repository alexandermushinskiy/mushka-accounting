using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mushka.Legacy.Domain.Dto;
using Mushka.Legacy.Domain.Entities;
using Mushka.Legacy.Domain.Models;

namespace Mushka.Legacy.Domain.Extensibility.Repositories
{
    public interface IOrderRepository : IRepositoryBase<Order>
    {
        Task<IEnumerable<OrderSummaryDto>> SearchAsync(SearchOrdersFilter searchOrdersFilter, CancellationToken cancellationToken = default(CancellationToken));

        Task<int> GetCountAsync(SearchOrdersFilter searchOrdersFilter, CancellationToken cancellationToken = default(CancellationToken));

        Task<int> GetSoldProductCount(Guid productId, CancellationToken cancellationToken = default(CancellationToken));
    }
}