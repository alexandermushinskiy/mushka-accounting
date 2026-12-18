using System;

namespace Mushka.Api.Supplies.Models;

public class SearchSuppliesRequestModel
{
    public string SearchKey { get; set; }

    public Guid? ProductId { get; set; }
}
