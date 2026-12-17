using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Products.Commands;

public sealed class ProductCommandHandler :
    ICommandHandler<CreateProductCommand>,
    ICommandHandler<UpdateProductCommand>,
    ICommandHandler<ArchiveProductCommand>,
    ICommandHandler<RestoreProductCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductRepository _productRepository;
    private readonly IGuidProvider _guidProvider;

    public ProductCommandHandler(
        IUnitOfWork unitOfWork,
        IProductRepository productRepository,
        IGuidProvider guidProvider)
    {
        _unitOfWork = unitOfWork;
        _productRepository = productRepository;
        _guidProvider = guidProvider;
    }

    public async ValueTask<Unit> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var sku = new Sku(command.Sku);

        await EnsureUniqueAsync(sku, exceptProductId: null, cancellationToken);

        var product = Product.IsHosiery(command.Type)
            ? CreateHosieryProduct(command, sku)
            : CreateAccessoryProduct(command, sku);

        await _productRepository.InsertAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await GetProduct(command.Id, cancellationToken);
        var sku = new Sku(command.Sku);
        var price = new Money(command.Price);

        await EnsureUniqueAsync(sku, product.Id, cancellationToken);

        if (Product.IsHosiery(product.Type))
        {
            product.UpdateHosiery(
                command.Name,
                command.Description,
                sku,
                price,
                CreateHosieryDetails(command.KnitType, command.Height),
                CreateVariantHosiery(command.Size),
                _guidProvider.NewGuid());
        }
        else
        {
            product.UpdateAccessory(
                command.Name,
                command.Description,
                sku,
                price,
                _guidProvider.NewGuid());
        }
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(ArchiveProductCommand command, CancellationToken cancellationToken)
    {
        var product = await GetProduct(command.ProductId, cancellationToken);

        product.Archive(new Sku(command.Sku));
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(RestoreProductCommand command, CancellationToken cancellationToken)
    {
        var product = await GetProduct(command.ProductId, cancellationToken);

        product.Restore(new Sku(command.Sku));
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private Product CreateHosieryProduct(CreateProductCommand command, Sku sku) =>
        Product.CreateHosiery(
            id: _guidProvider.NewGuid(),
            name: command.Name,
            description: command.Description,
            type: command.Type,
            hosiery: CreateHosieryDetails(command.KnitType, command.Height),
            variantId: _guidProvider.NewGuid(),
            sku: sku,
            variantHosiery: CreateVariantHosiery(command.Size),
            recommendedPrice: new Money(command.Price));

    private Product CreateAccessoryProduct(CreateProductCommand command, Sku sku) =>
        Product.CreateAccessory(
            id: _guidProvider.NewGuid(),
            name: command.Name,
            description: command.Description,
            type: command.Type,
            variantId: _guidProvider.NewGuid(),
            sku: sku,
            recommendedPrice: new Money(command.Price));

    private static HosieryVariantDetails CreateVariantHosiery(string? size)
    {
        ApplicationValidationException.ThrowIfNullOrWhiteSpace(size);
        return new HosieryVariantDetails(new Size(size));
    }

    private static HosieryDetails CreateHosieryDetails(KnitType? knitType, int? height)
    {
        ApplicationValidationException.ThrowIfNull(knitType);
        ApplicationValidationException.ThrowIfNull(height);

        return new HosieryDetails(knitType.Value, height.Value);
    }
    private async Task<Product> GetProduct(Guid productId, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(product, ProductErrors.ProductNotFound);

        return product!;
    }

    public async Task EnsureUniqueAsync(Sku sku, Guid? exceptProductId, CancellationToken cancellationToken = default)
    {
        if (await _productRepository.SkuExistsAsync(sku, exceptProductId, cancellationToken))
        {
            throw new BusinessLogicException(ProductErrors.ProductWithVendorCodeExist);
        }
    }
}
