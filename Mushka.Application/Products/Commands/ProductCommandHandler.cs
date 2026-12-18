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
    ICommandHandler<CreateHosieryProductCommand>,
    ICommandHandler<UpdateHosieryProductCommand>,
    ICommandHandler<CreateAccessoryProductCommand>,
    ICommandHandler<UpdateAccessoryProductCommand>,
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

    public async ValueTask<Unit> Handle(CreateHosieryProductCommand command, CancellationToken cancellationToken)
    {
        var sku = new Sku(command.Sku);

        await EnsureUniqueAsync(sku, exceptProductId: null, cancellationToken);

        var product = HosieryProduct.Create(
            id: _guidProvider.NewGuid(),
            name: command.Name,
            description: command.Description,
            type: command.Type,
            knitType: command.KnitType,
            height: command.Height,
            variantId: _guidProvider.NewGuid(),
            sku: sku,
            variantDetails: CreateVariantDetails(command.Size),
            recommendedPrice: new Money(command.Price));

        await _productRepository.InsertAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(UpdateHosieryProductCommand command, CancellationToken cancellationToken)
    {
        var product = await GetProduct<HosieryProduct>(command.Id, ProductErrors.ProductIsNotHosiery, cancellationToken);
        var sku = new Sku(command.Sku);

        await EnsureUniqueAsync(sku, product.Id, cancellationToken);

        product.Update(
            command.Name,
            command.Description,
            sku,
            new Money(command.Price),
            command.KnitType,
            command.Height,
            CreateVariantDetails(command.Size),
            _guidProvider.NewGuid());
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(CreateAccessoryProductCommand command, CancellationToken cancellationToken)
    {
        var sku = new Sku(command.Sku);

        await EnsureUniqueAsync(sku, exceptProductId: null, cancellationToken);

        var product = AccessoryProduct.Create(
            id: _guidProvider.NewGuid(),
            name: command.Name,
            description: command.Description,
            type: command.Type,
            variantId: _guidProvider.NewGuid(),
            sku: sku,
            recommendedPrice: new Money(command.Price));

        await _productRepository.InsertAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(UpdateAccessoryProductCommand command, CancellationToken cancellationToken)
    {
        var product = await GetProduct<AccessoryProduct>(command.Id, ProductErrors.ProductIsNotAccessory, cancellationToken);
        var sku = new Sku(command.Sku);

        await EnsureUniqueAsync(sku, product.Id, cancellationToken);

        product.Update(
            command.Name,
            command.Description,
            sku,
            new Money(command.Price),
            _guidProvider.NewGuid());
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

    private static HosieryVariantDetails CreateVariantDetails(string? size)
    {
        ApplicationValidationException.ThrowIfNullOrWhiteSpace(size);
        return new HosieryVariantDetails(new Size(size));
    }

    private async Task<Product> GetProduct(Guid productId, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(product, ProductErrors.ProductNotFound);

        return product!;
    }

    private async Task<TProduct> GetProduct<TProduct>(Guid productId, Error wrongKindError, CancellationToken cancellationToken)
        where TProduct : Product
    {
        var product = await GetProduct(productId, cancellationToken);

        return product as TProduct ?? throw new BusinessLogicException(wrongKindError);
    }

    private async Task EnsureUniqueAsync(Sku sku, Guid? exceptProductId, CancellationToken cancellationToken = default)
    {
        if (await _productRepository.SkuExistsAsync(sku, exceptProductId, cancellationToken))
        {
            throw new BusinessLogicException(ProductErrors.ProductWithVendorCodeExist);
        }
    }
}
