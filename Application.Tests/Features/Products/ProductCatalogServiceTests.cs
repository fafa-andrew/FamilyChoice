using Application.Abstractions.Data.Repositories;
using Application.Features.Carts;
using Application.Features.Products;
using Application.Tests.Helpers;
using AwesomeAssertions;
using Domain.Entities.Products;
using Moq;

namespace Application.Tests.Features.Products;

public class ProductCatalogServiceTests
{
    private static ProductCatalogService CreateSut(params Product[] products) =>
        CreateSut(new Dictionary<int, int>(), products);

    private static ProductCatalogService CreateSut(Dictionary<int, int> cartQuantities, params Product[] products)
    {
        var repository = RepositoryMocks.For(products);
        var unitOfWork = new Mock<IUnitOfWork>();
        var mapper = TestMapper.Create();
        var productService = new ProductService(repository.Object, unitOfWork.Object, mapper);

        var cart = new CachedCart(cartQuantities, null);
        var cachedCartService = new Mock<ICachedCartService>();
        cachedCartService.Setup(x => x.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(cart);

        return new ProductCatalogService(productService, cachedCartService.Object);
    }

    [Fact]
    public async Task GetShopAsync_ProductAvailability_ReturnsOnlyPurchasableProductsAndSizes()
    {
        var available = TestEntities.CreateProduct(id: 10);
        var availableSize = available.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);
        availableSize.WithId(101);
        available.AddVariant("GARI-10KG", UnitOfMeasure.Kg, 10, 22000);
        available.MarkVariantUnavailable("GARI-10KG");
        var inactive = TestEntities.CreateProduct(id: 11);
        inactive.AddVariant("HIDDEN-5KG", UnitOfMeasure.Kg, 5, 12000);
        inactive.Deactivate();
        var unavailable = TestEntities.CreateProduct(id: 12);
        unavailable.AddVariant("UNAVAILABLE-5KG", UnitOfMeasure.Kg, 5, 12000);
        unavailable.MarkVariantUnavailable("UNAVAILABLE-5KG");
        var withoutSizes = TestEntities.CreateProduct(id: 13);
        var sut = CreateSut(available, inactive, unavailable, withoutSizes);

        var result = await sut.GetShopAsync();

        var product = result.Products.Should().ContainSingle().Which;
        product.Id.Should().Be(10);
        var size = product.Variants.Should().ContainSingle().Which;
        size.Id.Should().Be(101);
    }

    [Fact]
    public async Task GetShopAsync_CategoryAndLocalNameSearch_ReturnsMatchingProductAndPreservesFilters()
    {
        var matching = Product.Create("Cocoyam leaves", Category.Vegetables, "Kontomire");
        matching.AddVariant("KONTOMIRE-PACK", UnitOfMeasure.Pack, 1, 1500);
        var otherCategory = Product.Create("Kontomire seasoning", Category.Spices);
        otherCategory.AddVariant("SEASONING-PACK", UnitOfMeasure.Pack, 1, 2000);
        var otherName = Product.Create("Tomatoes", Category.Vegetables);
        otherName.AddVariant("TOMATOES-PACK", UnitOfMeasure.Pack, 1, 2500);
        var sut = CreateSut(matching, otherCategory, otherName);

        var result = await sut.GetShopAsync("  KONTOMIRE  ", Category.Vegetables);

        var product = result.Products.Should().ContainSingle().Which;
        product.Name.Should().Be("Cocoyam leaves");
        product.LocalName.Should().Be("Kontomire");
        result.Search.Should().Be("KONTOMIRE");
        result.SelectedCategory.Should().Be(Category.Vegetables);
    }

    [Theory]
    [InlineData(UnitOfMeasure.Kg, 5, "5 kg")]
    [InlineData(UnitOfMeasure.Gram, 250, "250 g")]
    [InlineData(UnitOfMeasure.Litre, 2, "2 L")]
    [InlineData(UnitOfMeasure.Pack, 1, "1 Pack")]
    [InlineData(UnitOfMeasure.MargarineTin, 1, "1 Margarine Tin")]
    public async Task GetShopAsync_VariantSizeAndPrice_ReturnsFormattedLabels(
        UnitOfMeasure unit,
        long packSize,
        string expectedSizeLabel)
    {
        var product = TestEntities.CreateProduct();
        product.AddVariant("GARI-SIZE", unit, packSize, 12050);
        var sut = CreateSut(product);

        var result = await sut.GetShopAsync();

        var card = result.Products.Should().ContainSingle().Which;
        var size = card.Variants.Should().ContainSingle().Which;
        size.SizeLabel.Should().Be(expectedSizeLabel);
        size.PriceLabel.Should().Be("GHS 120.50");
    }

    [Theory]
    [InlineData(Category.FishAndMeat, "Proteins", "~/images/products/fish.svg")]
    [InlineData(Category.Vegetables, "Vegetables", "~/images/products/leaf.svg")]
    [InlineData(Category.GrainsAndNuts, "Grains And Nuts", "~/images/products/sack.svg")]
    [InlineData(Category.Staples, "Staples", "~/images/products/yam.svg")]
    [InlineData(Category.Spices, "Spices", "~/images/products/spice.svg")]
    [InlineData(Category.Oils, "Oils", "~/images/products/bottle.svg")]
    public async Task GetShopAsync_ProductCategory_ReturnsCategoryLabelAndIcon(
        Category category,
        string expectedLabel,
        string expectedIcon)
    {
        var product = Product.Create("Sample product", category);
        product.AddVariant("SAMPLE-PACK", UnitOfMeasure.Pack, 1, 1000);
        var sut = CreateSut(product);

        var result = await sut.GetShopAsync();

        var card = result.Products.Should().ContainSingle().Which;
        card.CategoryLabel.Should().Be(expectedLabel);
        card.IconPath.Should().Be(expectedIcon);
        result.Categories[category].Should().Be(expectedLabel);
    }

    [Fact]
    public async Task GetShopAsync_EmptyCatalogueAndBlankSearch_ReturnsEmptyProductsAndAllCategories()
    {
        var sut = CreateSut();

        var result = await sut.GetShopAsync("   ");

        result.Products.Should().BeEmpty();
        result.Search.Should().BeNull();
        result.SelectedCategory.Should().BeNull();
        result.Categories.Should().HaveCount(6);
        Category[] expectedCategories =
        [
            Category.FishAndMeat,
            Category.Vegetables,
            Category.GrainsAndNuts,
            Category.Staples,
            Category.Spices,
            Category.Oils
        ];
        result.Categories.Keys.Should().BeEquivalentTo(expectedCategories);
    }

    [Fact]
    public async Task GetShopAsync_SearchWithoutMatches_ReturnsEmptyProductsAndRetainsSearch()
    {
        var product = TestEntities.CreateProduct();
        product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);
        var sut = CreateSut(product);

        var result = await sut.GetShopAsync("Tilapia");

        result.Products.Should().BeEmpty();
        result.Search.Should().Be("Tilapia");
    }

    [Fact]
    public async Task GetShopAsync_UnsortedProductsAndPrices_ReturnsProductsByNameAndSizesByPrice()
    {
        var yam = TestEntities.CreateProduct("Yam", 10);
        yam.AddVariant("YAM-LARGE", UnitOfMeasure.Kg, 10, 20000);
        yam.AddVariant("YAM-SMALL", UnitOfMeasure.Kg, 5, 11000);
        var gari = TestEntities.CreateProduct("Gari", 11);
        gari.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);
        var sut = CreateSut(yam, gari);

        var result = await sut.GetShopAsync();

        var names = result.Products.Select(x => x.Name);
        names.Should().Equal("Gari", "Yam");
        var sizes = result.Products[1].Variants.Select(x => x.SizeLabel);
        sizes.Should().Equal("5 kg", "10 kg");
    }

    [Fact]
    public async Task GetShopAsync_SizesInTheBasket_ReturnsTheirBasketQuantities()
    {
        var product = TestEntities.CreateProduct();
        var inBasket = TestEntities.CreateVariant(id: 1, sku: "GARI-5KG", packSize: 5, product: product);
        TestEntities.CreateVariant(id: 2, sku: "GARI-10KG", packSize: 10, pricePesewas: 22000, product: product);
        var cartQuantities = new Dictionary<int, int> { [inBasket.Id] = 3 };
        var sut = CreateSut(cartQuantities, product);

        var result = await sut.GetShopAsync();

        var quantities = result.Products.Single().Variants.ToDictionary(x => x.Id, x => x.CartQuantity);
        quantities.Should().Equal(new Dictionary<int, int> { [1] = 3, [2] = 0 });
    }
}
