using Application.Abstractions.Data.Repositories;
using Application.Features.Products;
using Application.Tests.Helpers;
using AwesomeAssertions;
using Domain.Entities.Products;
using Domain.Exceptions;
using Moq;

namespace Application.Tests.Features.Products;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private ProductService CreateSut(Mock<IBaseRepository<Product>> repository) =>
        new(repository.Object, _unitOfWork.Object, TestMapper.Create());

    [Fact]
    public async Task CreateAsync_ValidDto_AddsActiveProductAndSaves()
    {
        var repository = RepositoryMocks.For<Product>();
        Product? added = null;
        repository.Setup(x => x.AddAsync(It.IsAny<Product>())).Callback<Product>(x => added = x);

        var result = await CreateSut(repository).CreateAsync(new ProductDto { Name = "Gari", Category = Category.Staples });

        added.Should().NotBeNull();
        result.IsActive.Should().BeTrue();
        result.Name.Should().Be("Gari");
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ExistingProduct_ChangesFieldsAndSaves()
    {
        var product = TestEntities.CreateProduct(id: 10);
        var repository = RepositoryMocks.For(product);

        await CreateSut(repository).UpdateAsync(new ProductDto
        {
            Id = 10,
            Name = "Gari (white)",
            LocalName = "Gari",
            Category = Category.GrainsAndNuts
        });

        product.Name.Should().Be("Gari (white)");
        product.LocalName.Should().Be("Gari");
        product.Category.Should().Be(Category.GrainsAndNuts);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddVariantAsync_NewSku_AddsVariantThroughProduct()
    {
        var product = TestEntities.CreateProduct(id: 10);
        var repository = RepositoryMocks.For(product);
        var dto = new ProductVariantDto { ProductId = 10, Sku = "gari-5kg", Unit = UnitOfMeasure.Kg, PackSize = 5, PricePesewas = 12000 };

        var result = await CreateSut(repository).AddVariantAsync(dto);

        result.Sku.Should().Be("GARI-5KG");
        product.Variants.Should().ContainSingle();
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddVariantAsync_DuplicateSku_ThrowsAndDoesNotSave()
    {
        var product = TestEntities.CreateProduct(id: 10);
        product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);
        var repository = RepositoryMocks.For(product);
        var dto = new ProductVariantDto { ProductId = 10, Sku = "GARI-5KG", Unit = UnitOfMeasure.Kg, PackSize = 10, PricePesewas = 22000 };

        var act = () => CreateSut(repository).AddVariantAsync(dto);

        await act.Should().ThrowAsync<DomainException>();
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateVariantPriceAsync_ExistingSku_ChangesPriceAndSaves()
    {
        var product = TestEntities.CreateProduct(id: 10);
        var variant = product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);
        var repository = RepositoryMocks.For(product);

        await CreateSut(repository).UpdateVariantPriceAsync(10, "GARI-5KG", 13000);

        variant.PricePesewas.Should().Be(13000);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_ActiveProduct_DeactivatesAndSaves()
    {
        var product = TestEntities.CreateProduct(id: 10);
        var repository = RepositoryMocks.For(product);

        await CreateSut(repository).DeactivateAsync(10);

        product.IsActive.Should().BeFalse();
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetWithVariantsAsync_ProductWithVariants_MapsVariants()
    {
        var product = TestEntities.CreateProduct(id: 10);
        product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);
        product.AddVariant("GARI-10KG", UnitOfMeasure.Kg, 10, 22000);
        var repository = RepositoryMocks.For(product);

        var result = await CreateSut(repository).GetWithVariantsAsync(10);

        result.Variants.Should().HaveCount(2);
        result.Variants.Select(x => x.Sku).Should().BeEquivalentTo("GARI-5KG", "GARI-10KG");
    }
}
