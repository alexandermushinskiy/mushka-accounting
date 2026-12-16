using System;
using Mushka.Legacy.Domain.Entities;

namespace Mushka.Legacy.Domain.Extensibility.Repositories
{
    public interface ICorporateOrderRepository : IRepositoryBase<CorporateOrder>
    {
        void DeleteProducts(Guid corporateOrderId);
    }
}