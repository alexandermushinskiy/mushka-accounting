using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Application.Products;
using Mushka.Application.Products.Commands;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Products.Commands;

public class ProductCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IProductRepository> _productRepository;
    private readonly Mock<IGuidProvider> _guidProvider;
    private readonly ProductCommandHandler _handler;

    public ProductCommandHandlerTests()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _productRepository = new Mock<IProductRepository>();
        _guidProvider = new Mock<IGuidProvider>();
        _guidProvider.Setup(provider => provider.NewGuid()).Returns(() => Guid.NewGuid());
        _handler = new ProductCommandHandler(
            _unitOfWork.Object,
            _productRepository.Object,
            _guidProvider.Object);
    }

    [Fact]
    public async Task Create_WhenSkuExists_ThrowsBusinessLogicException()
    {
        SetupSkuExists(true);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(CreateCommand("SK-1"), CancellationToken.None).AsTask());

        exception.Should().BeOfType<BusinessLogicException>();
        _productRepository.Verify(
            repository => repository.InsertAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_InsertsProductWithFirstVariantAndSaves()
    {
        SetupSkuExists(false);
        Product inserted = null!;
        _productRepository
            .Setup(repository => repository.InsertAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Callback<Product, CancellationToken>((product, _) => inserted = product)
            .Returns(Task.CompletedTask);

        await _handler.Handle(CreateCommand("sk-1"), CancellationToken.None);

        var hosiery = inserted.Should().BeOfType<HosieryProduct>().Subject;
        hosiery.KnitType.Should().Be(KnitType.Classic);
        hosiery.Height.Should().Be(20);
        inserted.Name.Should().Be("Socks");
        inserted.Variants.Should().ContainSingle(variant => variant.Sku == new Sku("SK-1"));
        _productRepository.Verify(
            repository => repository.SkuExistsAsync(new Sku("SK-1"), null, It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_WhenProductIsMissing_ThrowsEntityNotFoundException()
    {
        var command = UpdateCommand(Guid.NewGuid(), "SK-1", 10);
        SetupProduct(command.Id, null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_ChecksSkuIgnoringTheUpdatedProduct_AndAppliesChanges()
    {
        var product = NewProductWithVariant("SK-1");
        var command = UpdateCommand(product.Id, "sk-1", 12);
        SetupProduct(product.Id, product);
        SetupSkuExists(false);

        await _handler.Handle(command, CancellationToken.None);

        _productRepository.Verify(
            repository => repository.SkuExistsAsync(new Sku("SK-1"), product.Id, It.IsAny<CancellationToken>()),
            Times.Once);
        product.Name.Should().Be("Socks 2");
        product.KnitType.Should().Be(KnitType.Terry);
        product.Height.Should().Be(35);
        product.GetVariant(new Sku("SK-1")).Price.Value.Should().Be(12);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_WhenSkuBelongsToAnotherProduct_ThrowsBeforeChangingAnything()
    {
        var product = NewProductWithVariant("SK-1");
        var command = UpdateCommand(product.Id, "SK-2", 12);
        SetupProduct(product.Id, product);
        SetupSkuExists(true);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<BusinessLogicException>();
        product.Name.Should().Be("Socks");
        product.Variants.Should().ContainSingle();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAccessory_InsertsAccessoryWithFirstVariantAndSaves()
    {
        SetupSkuExists(false);
        Product inserted = null!;
        _productRepository
            .Setup(repository => repository.InsertAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Callback<Product, CancellationToken>((product, _) => inserted = product)
            .Returns(Task.CompletedTask);

        await _handler.Handle(new CreateAccessoryProductCommand("Box", null, ProductType.Packaging, "box-1", 7), CancellationToken.None);

        inserted.Should().BeOfType<AccessoryProduct>();
        inserted.Variants.Should().ContainSingle(variant => variant.Sku == new Sku("BOX-1") && variant.SizeName == null);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAccessory_WhenSkuExists_ThrowsBusinessLogicException()
    {
        SetupSkuExists(true);

        var exception = await Record.ExceptionAsync(() =>
            _handler.Handle(new CreateAccessoryProductCommand("Box", null, ProductType.Packaging, "BOX-1", 7), CancellationToken.None).AsTask());

        exception.Should().BeOfType<BusinessLogicException>();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAccessory_AppliesChangesAndSaves()
    {
        var product = NewAccessoryWithVariant("BOX-1");
        SetupProduct(product.Id, product);
        SetupSkuExists(false);

        await _handler.Handle(new UpdateAccessoryProductCommand(product.Id, "Big box", "Cardboard", "BOX-1", 9), CancellationToken.None);

        product.Name.Should().Be("Big box");
        product.Description.Should().Be("Cardboard");
        product.GetVariant(new Sku("BOX-1")).Price.Value.Should().Be(9);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateHosiery_OnAccessory_ThrowsProductIsNotHosiery()
    {
        var product = NewAccessoryWithVariant("BOX-1");
        SetupProduct(product.Id, product);
        SetupSkuExists(false);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(UpdateCommand(product.Id, "BOX-1", 9), CancellationToken.None).AsTask());

        exception.Should().BeOfType<BusinessLogicException>()
            .Which.Code.Should().Be(ProductErrors.ProductIsNotHosiery.Code);
        product.Name.Should().Be("Box");
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAccessory_OnHosiery_ThrowsProductIsNotAccessory()
    {
        var product = NewProductWithVariant("SK-1");
        SetupProduct(product.Id, product);
        SetupSkuExists(false);

        var exception = await Record.ExceptionAsync(() =>
            _handler.Handle(new UpdateAccessoryProductCommand(product.Id, "Box", null, "SK-1", 9), CancellationToken.None).AsTask());

        exception.Should().BeOfType<BusinessLogicException>()
            .Which.Code.Should().Be(ProductErrors.ProductIsNotAccessory.Code);
        product.Name.Should().Be("Socks");
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Archive_WhenProductIsMissing_ThrowsEntityNotFoundException()
    {
        var command = new ArchiveProductCommand(Guid.NewGuid(), It.IsAny<string>());
        SetupProduct(command.ProductId, null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
        _productRepository.Verify(repository => repository.Delete(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task Archive_ArchivesProductAndSaves_WithoutDeleting()
    {
        var product = NewProductWithVariant("SK-1");
        var command = new ArchiveProductCommand(product.Id, "SK-1");
        SetupProduct(product.Id, product);

        await _handler.Handle(command, CancellationToken.None);

        product.IsArchived.Should().BeTrue();
        _productRepository.Verify(repository => repository.Delete(It.IsAny<Product>()), Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ArchiveVariant_ArchivesOnlyThatVariant_AndSaves()
    {
        var product = NewProductWithVariant("SK-1");
        product.AddVariant(Guid.NewGuid(), new Sku("SK-2"), new HosieryVariantDetails(new Size("L")), new Money(5));
        SetupProduct(product.Id, product);

        await _handler.Handle(new ArchiveProductCommand(product.Id, "SK-1"), CancellationToken.None);

        product.GetVariant(new Sku("SK-1")).Status.Should().Be(VariantStatus.Archived);
        product.GetVariant(new Sku("SK-2")).Status.Should().Be(VariantStatus.Active);
        product.IsArchived.Should().BeFalse();
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ArchiveVariant_WhenProductIsMissing_ThrowsEntityNotFoundException()
    {
        var command = new ArchiveProductCommand(Guid.NewGuid(), It.IsAny<string>());
        SetupProduct(command.ProductId, null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(command, CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
    }

    [Fact]
    public async Task RestoreVariant_RestoresVariant_AndSaves()
    {
        var product = NewProductWithVariant("SK-1");
        product.Archive(new Sku("SK-1"));
        SetupProduct(product.Id, product);

        await _handler.Handle(new RestoreProductCommand(product.Id, "SK-1"), CancellationToken.None);

        product.GetVariant(new Sku("SK-1")).Status.Should().Be(VariantStatus.Active);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static HosieryProduct NewProductWithVariant(string sku) =>
        HosieryProduct.Create(Guid.NewGuid(), "Socks", null, ProductType.Socks, KnitType.Classic, 20, Guid.NewGuid(), new Sku(sku), new HosieryVariantDetails(new Size("M")), new Money(5));

    private void SetupSkuExists(bool exists) =>
        _productRepository
            .Setup(repository => repository.SkuExistsAsync(It.IsAny<Sku>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(exists);

    private void SetupProduct(Guid id, Product? product) =>
        _productRepository
            .Setup(repository => repository.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

    private static AccessoryProduct NewAccessoryWithVariant(string sku) =>
        AccessoryProduct.Create(Guid.NewGuid(), "Box", null, ProductType.Packaging, Guid.NewGuid(), new Sku(sku), new Money(5));

    private static CreateHosieryProductCommand CreateCommand(string sku) =>
        new CreateHosieryProductCommand("Socks", null, ProductType.Socks, KnitType.Classic, 20, sku, "M", 10);

    private static UpdateHosieryProductCommand UpdateCommand(Guid id, string sku, decimal price) =>
        new UpdateHosieryProductCommand(id, "Socks 2", null, KnitType.Terry, 35, sku, "M", price);
}
