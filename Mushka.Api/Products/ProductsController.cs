using Mediator;
using Microsoft.AspNetCore.Mvc;
using Mushka.Api.Products.Models;
using Mushka.Api.Products.Converters;
using Mushka.Application.Products.Commands;
using Mushka.Application.Products.Queries.GetProductDetails;
using Mushka.Application.Products.Queries.GetCostPrice;
using Mushka.Application.Products.Queries.GetSizes;
using Mushka.Application.Products.Queries.SelectProduct;
using System;
using System.Threading;
using System.Threading.Tasks;
using Mushka.Application.Products.Queries.GetProducts;
using Mushka.Api.Common;

namespace Mushka.Api.Products;

[Route("api/v1/products")]
public class ProductsController : ApiControllerBase
{
    private readonly IProductRequestConverter _productRequestConverter;

    public ProductsController(ISender sender, IProductRequestConverter productRequestConverter)
        : base(sender)
    {
        _productRequestConverter = productRequestConverter;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var product = await sender.Send(new GetProductsQuery(), cancellationToken);
        return Ok(product);
    }

    [HttpGet("{id:guid}/details")]
    public async Task<IActionResult> GetDetails(Guid id, CancellationToken cancellationToken)
    {
        var product = await sender.Send(new GetProductDetailsQuery(id), cancellationToken);
        return Ok(product);
    }

    [HttpGet("select")]
    public async Task<IActionResult> Select(bool inStock, CancellationToken cancellationToken)
    {
        var products = await sender.Send(new SelectProductsQuery(inStock), cancellationToken);
        return Ok(products);
    }

    /// <summary>Cost price by variant SKU (SKUs are unique across all products).</summary>
    [HttpGet("variants/{sku}/costprice")]
    public async Task<IActionResult> GetCostPrice(string sku, int productsCount = 1, CancellationToken cancellationToken = default)
    {
        var costPrice = await sender.Send(new GetProductCostPriceQuery(sku, productsCount), cancellationToken);
        return Ok(costPrice);
    }

    [HttpGet("sizes")]
    public async Task<IActionResult> GetSizes(CancellationToken cancellationToken)
    {
        var sizes = await sender.Send(new GetProductSizesQuery(), cancellationToken);
        return Ok(sizes);
    }

    [HttpPost("hosiery")]
    public async Task<IActionResult> PostHosiery([FromBody] CreateHosieryProductRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_productRequestConverter.ToCreateCommand(request), cancellationToken);
        return Ok();
    }

    [HttpPut("hosiery/{id:guid}")]
    public async Task<IActionResult> PutHosiery(Guid id, [FromBody] UpdateHosieryProductRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_productRequestConverter.ToUpdateCommand(id, request), cancellationToken);
        return Ok();
    }

    [HttpPost("accessories")]
    public async Task<IActionResult> PostAccessory([FromBody] CreateAccessoryProductRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_productRequestConverter.ToCreateCommand(request), cancellationToken);
        return Ok();
    }

    [HttpPut("accessories/{id:guid}")]
    public async Task<IActionResult> PutAccessory(Guid id, [FromBody] UpdateAccessoryProductRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_productRequestConverter.ToUpdateCommand(id, request), cancellationToken);
        return Ok();
    }

    [HttpPost("{id:guid}/variants/{sku}/archive")]
    public async Task<IActionResult> Archive(Guid id, string sku, CancellationToken cancellationToken)
    {
        await sender.Send(new ArchiveProductCommand(id, sku), cancellationToken);
        return Ok();
    }

    [HttpPost("{id:guid}/variants/{sku}/restore")]
    public async Task<IActionResult> Restore(Guid id, string sku, CancellationToken cancellationToken)
    {
        await sender.Send(new RestoreProductCommand(id, sku), cancellationToken);
        return Ok();
    }
}
