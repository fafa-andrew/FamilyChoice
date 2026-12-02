using Application.Abstractions.Carts;
using Application.Abstractions.Data;
using Application.Abstractions.Data.Repositories;
using Application.Features.Carts;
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
    public async Task AddItemAsync_NewVariant_SavesQuantityAndPreservesNotes()
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, "Call on arrival");
        var variant = TestEntities.CreateVariant(id: 1);
        var sut = CreateSut(cart, variant);

        await sut.AddItemAsync(1, 2);

        var expectedQuantities = new Dictionary<int, int> { [1] = 2 };
        var expected = new CachedCart(expectedQuantities, "Call on arrival");
        _savedCart.Should().BeEquivalentTo(expected);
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
    public async Task SetNotesAsync_ValidNotes_NormalizesAndPreservesItems(string? notes, string? expectedNotes)
    {
        var quantities = new Dictionary<int, int> { [1] = 2 };
        var cart = new CachedCart(quantities, "Old notes");
        var sut = CreateSut(cart);

        await sut.SetNotesAsync(notes);

        var expected = new CachedCart(quantities, expectedNotes);
        _savedCart.Should().BeEquivalentTo(expected);
        cart.Notes.Should().Be("Old notes");
    }

    [Fact]
    public async Task SetNotesAsync_NotesTooLong_ThrowsWithoutSaving()
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, null);
        var sut = CreateSut(cart);
        var notes = new string('a', 2001);

        var act = () => sut.SetNotesAsync(notes);

        await act.Should().ThrowAsync<ArgumentException>();
        _store.Verify(x => x.SaveAsync(It.IsAny<CachedCart>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SetNotesAsync_InvalidCharacters_ThrowsWithoutSaving()
    {
        var quantities = new Dictionary<int, int>();
        var cart = new CachedCart(quantities, null);
        var sut = CreateSut(cart);

        var act = () => sut.SetNotesAsync("<script>");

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
