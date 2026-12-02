using Application.Abstractions.Carts;
using Application.Abstractions.Data;
using Application.Abstractions.Data.Repositories;
using Application.Features.Carts;
using Application.Features.Products;
using Application.Tests.Helpers;
using AwesomeAssertions;
using Domain.Entities.Products;
using Domain.Exceptions;
using Moq;

namespace Application.Tests.Features.Carts;

public class CachedCartServiceTests
{
    private readonly Mock<ICartStore> _store = new();
    private CachedCart? _savedCart;

    private CachedCartService CreateSut(CachedCart cart, params ProductVariant[] variants)
    {
        _store.Setup(x => x.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(cart);
        _store.Setup(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()))
            .Callback<CachedCart, CancellationToken>((saved, _) => _savedCart = saved)
            .Returns(Task.CompletedTask);
        var repository = RepositoryMocks.For(variants);
        return new CachedCartService(_store.Object, repository.Object);
    }

    [Fact]
    public async Task GetSummaryAsync_EmptyCart_ReturnsZeroTotalsAndPreservesNotes()
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, "Call on arrival");
        var sut = CreateSut(cart);

        var result = await sut.GetSummaryAsync();

        result.Items.Should().BeEmpty();
        result.ItemCount.Should().Be(0);
        result.Notes.Should().Be("Call on arrival");
        result.SubtotalLabel.Should().Be("GHS 0.00");
        result.DeliveryFeeLabel.Should().Be("GHS 0.00");
        result.TotalLabel.Should().Be("GHS 0.00");
        result.HasUnavailableItems.Should().BeFalse();
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetSummaryAsync_PriceChanged_UsesCurrentCataloguePriceAndCachedQuantity()
    {
        var quantities = new Dictionary<int, int> { [1] = 2 };
        var cart = new CachedCart(quantities, "Call on arrival");
        var product = TestEntities.CreateProduct();
        var variant = TestEntities.CreateVariant(id: 1, pricePesewas: 12000, product: product);
        product.UpdateVariantPrice(variant.Sku, 12550);
        var otherVariant = TestEntities.CreateVariant(id: 2, pricePesewas: 99999);
        var sut = CreateSut(cart, variant, otherVariant);

        var result = await sut.GetSummaryAsync();

        var item = result.Items.Should().ContainSingle().Which;
        item.ProductVariantId.Should().Be(1);
        item.ProductName.Should().Be("Gari");
        item.SizeLabel.Should().Be("5 kg");
        item.Quantity.Should().Be(2);
        result.ItemCount.Should().Be(2);
        item.UnitPriceLabel.Should().Be("GHS 125.50");
        item.TotalPriceLabel.Should().Be("GHS 251.00");
        item.IsAvailable.Should().BeTrue();
        result.SubtotalLabel.Should().Be("GHS 251.00");
        result.DeliveryFeeLabel.Should().Be("GHS 25.00");
        result.TotalLabel.Should().Be("GHS 276.00");
        result.Notes.Should().Be("Call on arrival");
        result.HasUnavailableItems.Should().BeFalse();
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task GetSummaryAsync_UnavailableItem_RemainsVisibleButDoesNotAffectTotals(bool isActive, bool isAvailable)
    {
        var quantities = new Dictionary<int, int> { [1] = 1, [2] = 10 };
        var cart = new CachedCart(quantities, null);
        var available = TestEntities.CreateVariant(id: 1, pricePesewas: 10000);
        var product = TestEntities.CreateProduct();
        var unavailable = TestEntities.CreateVariant(id: 2, pricePesewas: 50000, product: product);
        if (!isActive) product.Deactivate();
        if (!isAvailable) product.MarkVariantUnavailable(unavailable.Sku);
        var sut = CreateSut(cart, available, unavailable);

        var result = await sut.GetSummaryAsync();

        result.Items.Should().HaveCount(2);
        var item = result.Items.Single(x => x.ProductVariantId == 2);
        result.ItemCount.Should().Be(11);
        item.IsAvailable.Should().BeFalse();
        item.UnitPriceLabel.Should().Be("GHS 500.00");
        item.TotalPriceLabel.Should().Be("—");
        result.SubtotalLabel.Should().Be("GHS 100.00");
        result.DeliveryFeeLabel.Should().Be("GHS 25.00");
        result.TotalLabel.Should().Be("GHS 125.00");
        result.HasUnavailableItems.Should().BeTrue();
        quantities.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetSummaryAsync_DeletedVariant_ReturnsRemovableUnavailableLine()
    {
        var quantities = new Dictionary<int, int> { [99] = 3 };
        var cart = new CachedCart(quantities, null);
        var sut = CreateSut(cart);

        var result = await sut.GetSummaryAsync();

        var item = result.Items.Should().ContainSingle().Which;
        item.ProductVariantId.Should().Be(99);
        item.ProductName.Should().Be("Unavailable product");
        item.Quantity.Should().Be(3);
        result.ItemCount.Should().Be(3);
        item.UnitPriceLabel.Should().Be("—");
        item.TotalPriceLabel.Should().Be("—");
        item.IsAvailable.Should().BeFalse();
        result.TotalLabel.Should().Be("GHS 0.00");
        result.HasUnavailableItems.Should().BeTrue();
        quantities[99].Should().Be(3);
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetSummaryAsync_AllItemsUnavailable_ReturnsZeroTotals()
    {
        var quantities = new Dictionary<int, int> { [1] = 2 };
        var cart = new CachedCart(quantities, null);
        var product = TestEntities.CreateProduct();
        var variant = TestEntities.CreateVariant(id: 1, product: product);
        product.MarkVariantUnavailable(variant.Sku);
        var sut = CreateSut(cart, variant);

        var result = await sut.GetSummaryAsync();

        result.Items.Should().ContainSingle();
        result.SubtotalLabel.Should().Be("GHS 0.00");
        result.DeliveryFeeLabel.Should().Be("GHS 0.00");
        result.TotalLabel.Should().Be("GHS 0.00");
        result.HasUnavailableItems.Should().BeTrue();
    }

    [Theory]
    [InlineData(49_999L, "GHS 25.00", "GHS 524.99")]
    [InlineData(50_000L, "GHS 0.00", "GHS 500.00")]
    [InlineData(50_001L, "GHS 0.00", "GHS 500.01")]
    public async Task GetSummaryAsync_DeliveryThreshold_AppliesCurrentDeliveryFeeRule(
        long pricePesewas,
        string expectedFee,
        string expectedTotal)
    {
        var quantities = new Dictionary<int, int> { [1] = 1 };
        var cart = new CachedCart(quantities, null);
        var variant = TestEntities.CreateVariant(id: 1, pricePesewas: pricePesewas);
        var sut = CreateSut(cart, variant);

        var result = await sut.GetSummaryAsync();

        result.DeliveryFeeLabel.Should().Be(expectedFee);
        result.TotalLabel.Should().Be(expectedTotal);
    }

    [Fact]
    public async Task GetSummaryAsync_MultipleVariants_AddsLineTotals()
    {
        var quantities = new Dictionary<int, int> { [1] = 2, [2] = 3 };
        var cart = new CachedCart(quantities, null);
        var first = TestEntities.CreateVariant(id: 1, pricePesewas: 12000);
        var second = TestEntities.CreateVariant(id: 2, pricePesewas: 1500);
        var sut = CreateSut(cart, first, second);

        var result = await sut.GetSummaryAsync();

        result.Items.Should().HaveCount(2);
        result.SubtotalLabel.Should().Be("GHS 285.00");
        result.ItemCount.Should().Be(5);
        result.DeliveryFeeLabel.Should().Be("GHS 25.00");
        result.TotalLabel.Should().Be("GHS 310.00");
    }

    [Fact]
    public async Task GetSummaryAsync_ItemInBasket_UsesItsCategoryIcon()
    {
        var quantities = new Dictionary<int, int> { [1] = 1 };
        var cart = new CachedCart(quantities, null);
        var variant = TestEntities.CreateVariant(id: 1);
        var sut = CreateSut(cart, variant);

        var result = await sut.GetSummaryAsync();

        var expectedIconPath = CategoryIconResolver.PathFor(variant.Product.Category);
        result.Items.Single().IconPath.Should().Be(expectedIconPath);
    }

    [Fact]
    public async Task GetSummaryAsync_LineTotalOverflow_ThrowsWithoutChangingCart()
    {
        var quantities = new Dictionary<int, int> { [1] = 2 };
        var cart = new CachedCart(quantities, null);
        var variant = TestEntities.CreateVariant(id: 1, pricePesewas: long.MaxValue);
        var sut = CreateSut(cart, variant);

        var act = () => sut.GetSummaryAsync();

        await act.Should().ThrowAsync<OverflowException>();
        quantities[1].Should().Be(2);
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_NewVariant_SavesQuantityAndPreservesNotes()
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, "Call on arrival");
        var variant = TestEntities.CreateVariant(id: 1);
        var sut = CreateSut(cart, variant);

        var productName = await sut.AddItemAsync(1, 2);

        var expectedQuantities = new Dictionary<int, int> { [1] = 2 };
        var expected = new CachedCart(expectedQuantities, "Call on arrival");
        _savedCart.Should().BeEquivalentTo(expected);
        productName.Should().Be("Gari");
        quantities.Should().BeEmpty();
    }

    [Fact]
    public async Task AddItemAsync_ExistingVariant_IncreasesQuantityWithoutMutatingStoredCart()
    {
        var quantities = new Dictionary<int, int> { [1] = 2 };
        var cart = new CachedCart(quantities, null);
        var variant = TestEntities.CreateVariant(id: 1);
        var sut = CreateSut(cart, variant);

        await sut.AddItemAsync(1, 3);

        var expectedQuantities = new Dictionary<int, int> { [1] = 5 };
        var expected = new CachedCart(expectedQuantities, null);
        _savedCart.Should().BeEquivalentTo(expected);
        quantities[1].Should().Be(2);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task AddItemAsync_ProductOrVariantUnavailable_ThrowsWithoutSaving(bool isActive, bool isAvailable)
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, null);
        var product = TestEntities.CreateProduct();
        var variant = TestEntities.CreateVariant(id: 1, product: product);
        if (!isActive) product.Deactivate();
        if (!isAvailable) product.MarkVariantUnavailable(variant.Sku);
        var sut = CreateSut(cart, variant);

        var act = () => sut.AddItemAsync(1, 1);

        await act.Should().ThrowAsync<DomainException>();
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1001)]
    public async Task AddItemAsync_InvalidQuantity_ThrowsWithoutSaving(int quantity)
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, null);
        var sut = CreateSut(cart);

        var act = () => sut.AddItemAsync(1, quantity);

        await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_CombinedQuantityExceedsLimit_ThrowsWithoutChangingCart()
    {
        var quantities = new Dictionary<int, int> { [1] = 1000 };
        var cart = new CachedCart(quantities, null);
        var variant = TestEntities.CreateVariant(id: 1);
        var sut = CreateSut(cart, variant);

        var act = () => sut.AddItemAsync(1, 1);

        await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
        quantities[1].Should().Be(1000);
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_UnknownVariant_ThrowsWithoutSaving()
    {
        var repository = new Mock<IBaseRepository<ProductVariant>>();
        repository.Setup(x => x.GetAsync(99, false,
                It.IsAny<Func<IQueryable<ProductVariant>, IQueryable<ProductVariant>>?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new RecordNotFoundException("Product variant not found."));
        var sut = new CachedCartService(_store.Object, repository.Object);

        var act = () => sut.AddItemAsync(99, 1);

        await act.Should().ThrowAsync<RecordNotFoundException>();
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateItemQuantityAsync_ExistingVariant_ReplacesQuantityAndPreservesNotes()
    {
        var quantities = new Dictionary<int, int> { [1] = 2 };
        var cart = new CachedCart(quantities, "Ripe plantain only");
        var variant = TestEntities.CreateVariant(id: 1);
        var sut = CreateSut(cart, variant);

        await sut.UpdateItemQuantityAsync(1, 6);

        var expectedQuantities = new Dictionary<int, int> { [1] = 6 };
        var expected = new CachedCart(expectedQuantities, "Ripe plantain only");
        _savedCart.Should().BeEquivalentTo(expected);
        quantities[1].Should().Be(2);
    }

    [Fact]
    public async Task UpdateItemQuantityAsync_UnknownCartItem_ThrowsWithoutSaving()
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, null);
        var sut = CreateSut(cart);

        var act = () => sut.UpdateItemQuantityAsync(99, 2);

        await act.Should().ThrowAsync<InvalidOperationException>();
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateItemQuantityAsync_VariantBecameUnavailable_ThrowsWithoutSaving()
    {
        var quantities = new Dictionary<int, int> { [1] = 2 };
        var cart = new CachedCart(quantities, null);
        var product = TestEntities.CreateProduct();
        var variant = TestEntities.CreateVariant(id: 1, product: product);
        product.MarkVariantUnavailable(variant.Sku);
        var sut = CreateSut(cart, variant);

        var act = () => sut.UpdateItemQuantityAsync(1, 3);

        await act.Should().ThrowAsync<DomainException>();
        quantities[1].Should().Be(2);
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DecreaseItemAsync_QuantityAboveOne_TakesOneAwayAndPreservesNotes()
    {
        var quantities = new Dictionary<int, int> { [1] = 3 };
        var cart = new CachedCart(quantities, "Ripe plantain only");
        var sut = CreateSut(cart);

        await sut.DecreaseItemAsync(1);

        var expectedQuantities = new Dictionary<int, int> { [1] = 2 };
        var expected = new CachedCart(expectedQuantities, "Ripe plantain only");
        _savedCart.Should().BeEquivalentTo(expected);
        quantities[1].Should().Be(3);
    }

    [Fact]
    public async Task DecreaseItemAsync_LastOne_RemovesTheItem()
    {
        var quantities = new Dictionary<int, int> { [1] = 1, [2] = 4 };
        var cart = new CachedCart(quantities, null);
        var sut = CreateSut(cart);

        await sut.DecreaseItemAsync(1);

        var expectedQuantities = new Dictionary<int, int> { [2] = 4 };
        var expected = new CachedCart(expectedQuantities, null);
        _savedCart.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task DecreaseItemAsync_UnknownCartItem_ThrowsWithoutSaving()
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, null);
        var sut = CreateSut(cart);

        var act = () => sut.DecreaseItemAsync(99);

        await act.Should().ThrowAsync<InvalidOperationException>();
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RemoveItemAsync_ItemWithoutCatalogueRecord_RemovesWithoutLoadingProduct()
    {
        var quantities = new Dictionary<int, int> { [1] = 2, [2] = 1 };
        var cart = new CachedCart(quantities, "Call on arrival");
        var sut = CreateSut(cart);

        await sut.RemoveItemAsync(1);

        var expectedQuantities = new Dictionary<int, int> { [2] = 1 };
        var expected = new CachedCart(expectedQuantities, "Call on arrival");
        _savedCart.Should().BeEquivalentTo(expected);
        quantities.Should().HaveCount(2);
    }

    [Fact]
    public async Task RemoveItemAsync_UnknownCartItem_ThrowsWithoutSaving()
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, null);
        var sut = CreateSut(cart);

        var act = () => sut.RemoveItemAsync(99);

        await act.Should().ThrowAsync<InvalidOperationException>();
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("  Call on arrival  ", "Call on arrival")]
    [InlineData("   ", null)]
    [InlineData(null, null)]
    public async Task UpdateNotesAsync_ValidNotes_NormalizesAndPreservesItems(string? notes, string? expectedNotes)
    {
        var quantities = new Dictionary<int, int> { [1] = 2 };
        var cart = new CachedCart(quantities, "Old notes");
        var sut = CreateSut(cart);

        await sut.UpdateNotesAsync(notes);

        var expected = new CachedCart(quantities, expectedNotes);
        _savedCart.Should().BeEquivalentTo(expected);
        cart.Notes.Should().Be("Old notes");
    }

    [Fact]
    public async Task UpdateNotesAsync_NotesTooLong_ThrowsWithoutSaving()
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, null);
        var sut = CreateSut(cart);
        var notes = new string('a', 2001);

        var act = () => sut.UpdateNotesAsync(notes);

        await act.Should().ThrowAsync<ArgumentException>();
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateNotesAsync_InvalidCharacters_ThrowsWithoutSaving()
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, null);
        var sut = CreateSut(cart);

        var act = () => sut.UpdateNotesAsync("<script>");

        await act.Should().ThrowAsync<ArgumentException>();
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ClearAsync_ExistingCart_DelegatesToStore()
    {
        var quantities = new Dictionary<int, int> { [1] = 2 };
        var cart = new CachedCart(quantities, "Call on arrival");
        var sut = CreateSut(cart);

        await sut.ClearAsync();

        _store.Verify(x => x.ClearAsync(It.IsAny<CancellationToken>()), Times.Once);
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
