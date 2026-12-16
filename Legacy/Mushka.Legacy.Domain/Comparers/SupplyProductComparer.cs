using System.Collections.Generic;
using Mushka.Legacy.Core;
using Mushka.Legacy.Domain.Entities;

namespace Mushka.Legacy.Domain.Comparers
{
    public class SupplyProductComparer : IEqualityComparer<SupplyProduct>
    {
        public bool Equals(SupplyProduct x, SupplyProduct y)
        {
            return x.ProductId == y.ProductId && x.SupplyId == y.SupplyId;
        }

        public int GetHashCode(SupplyProduct obj)
        {
            return HashCodeGenerator.GetFromValues(new { obj.ProductId, obj.SupplyId });
        }
    }
}