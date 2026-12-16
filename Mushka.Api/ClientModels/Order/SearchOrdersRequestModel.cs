using System;

namespace Mushka.Api.ClientModels.Order;

public class GetOrderRequestModel
{
    public string CustomerName { get; set; }
    public DateTime? OrderDateFrom { get; set; }
    public DateTime? OrderDateTo { get; set; }
    public string SortBy { get; set; }
    public SortDirection SortDirection { get; set; } = SortDirection.Desc;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public enum SortDirection
{
    Asc,
    Desc
}
