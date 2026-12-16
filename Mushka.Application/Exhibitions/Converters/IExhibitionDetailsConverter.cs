using System.Collections.Generic;
using Mushka.Application.Exhibitions.Queries.GetExhibitionDetails;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Sales.Exhibitions;

namespace Mushka.Application.Exhibitions.Converters;

public interface IExhibitionDetailsConverter
{
    ExhibitionDetailsReadModel ToReadModel(Exhibition exhibition, IEnumerable<Product> products);
}