using Mediator;
using Microsoft.AspNetCore.Mvc;
using Mushka.Api.ClientModels.Product;
using Mushka.Api.Converters.Products;
using Mushka.Application.Products.Commands;
using Mushka.Application.Products.Queries.GetProductDetails;
using Mushka.Application.Products.Queries.GetCostPrice;
using Mushka.Application.Products.Queries.GetSizes;
using Mushka.Application.Products.Queries.SelectProduct;
using System;
using System.Threading;
using System.Threading.Tasks;
using Mushka.Application.Products.Queries.GetProducts;

namespace Mushka.Api.Controllers;

[Route("api/v1/products")]
public class ProductsController : ControllerBase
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

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateProductRequestModel request, CancellationToken cancellationToken)
    {
        await sender.Send(_productRequestConverter.ToCreateCommand(request), cancellationToken);
        return Ok();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Put(Guid id, [FromBody] UpdateProductRequestModel request, CancellationToken cancellationToken)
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
