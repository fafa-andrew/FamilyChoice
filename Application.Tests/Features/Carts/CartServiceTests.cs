using Application.Abstractions.Data.Repositories;
using Application.Features.Carts;
using Application.Tests.Helpers;
using AwesomeAssertions;
using Domain.Entities.Orders;
using Domain.Entities.Products;
using Domain.Exceptions;
using Moq;

namespace Application.Tests.Features.Carts;

public class CartServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private CartService CreateSut(Mock<IBaseRepository<Cart>> carts, Mock<IBaseRepository<ProductVariant>>? variants = null) =>
        new(carts.Object, (variants ?? RepositoryMocks.For<ProductVariant>()).Object, _unitOfWork.Object, TestMapper.Create());

    [Fact]
    public async Task GetAsync_NoCart_ReturnsEmptyCartForCustomer()
    {
        var result = await CreateSut(RepositoryMocks.For<Cart>()).GetAsync(7);

        result.CustomerId.Should().Be(7);
        result.Items.Should().BeEmpty();
        result.SubtotalPesewas.Should().Be(0);
    }

    [Fact]
    public async Task GetAsync_CartWithItems_MapsCurrentVariantDetails()
    {
        var variant = TestEntities.CreateVariant(id: 1, pricePesewas: 12000);
        var cart = TestEntities.CreateCart(lines: (variant, 2));

        var result = await CreateSut(RepositoryMocks.For(cart)).GetAsync(7);

        var item = result.Items.Should().ContainSingle().Subject;
        item.ProductName.Should().Be("Gari");
        item.Sku.Should().Be("GARI-5KG");
        item.PackSize.Should().Be(5);
        item.UnitPricePesewas.Should().Be(12000);
        item.IsAvailable.Should().BeTrue();
        item.TotalPesewas.Should().Be(24000);
        result.SubtotalPesewas.Should().Be(24000);
    }

    [Fact]
    public async Task GetAsync_ProductDeactivated_MarksItemUnavailable()
    {
        var product = TestEntities.CreateProduct();
        var variant = TestEntities.CreateVariant(product: product);
        var cart = TestEntities.CreateCart(lines: (variant, 1));
        product.Deactivate();

        var result = await CreateSut(RepositoryMocks.For(cart)).GetAsync(7);

        result.Items.Should().ContainSingle().Which.IsAvailable.Should().BeFalse();
    }

    [Fact]
    public async Task AddItemAsync_NoCart_CreatesCartWithItemAndSaves()
    {
        var variant = TestEntities.CreateVariant(id: 1);
        var carts = RepositoryMocks.For<Cart>();
        Cart? added = null;
        carts.Setup(x => x.AddAsync(It.IsAny<Cart>())).Callback<Cart>(x => added = x);

        await CreateSut(carts, RepositoryMocks.For(variant)).AddItemAsync(7, 1, 2);

        added.Should().NotBeNull();
        added!.CustomerId.Should().Be(7);
        added.Items.Should().ContainSingle().Which.Quantity.Should().Be(2);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddItemAsync_VariantAlreadyInCart_AddsToQuantity()
    {
        var variant = TestEntities.CreateVariant(id: 1);
        var cart = TestEntities.CreateCart(lines: (variant, 2));
        var carts = RepositoryMocks.For(cart);

        await CreateSut(carts, RepositoryMocks.For(variant)).AddItemAsync(7, 1, 3);

        cart.Items.Should().ContainSingle().Which.Quantity.Should().Be(5);
        carts.Verify(x => x.AddAsync(It.IsAny<Cart>()), Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_UnavailableVariant_ThrowsAndDoesNotSave()
    {
        var product = TestEntities.CreateProduct();
        var variant = TestEntities.CreateVariant(id: 1, product: product);
        product.MarkVariantUnavailable(variant.Sku);

        var act = () => CreateSut(RepositoryMocks.For<Cart>(), RepositoryMocks.For(variant)).AddItemAsync(7, 1, 1);

        await act.Should().ThrowAsync<DomainException>();
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateItemQuantityAsync_NoCart_ThrowsInvalidOperationException()
    {
        var act = () => CreateSut(RepositoryMocks.For<Cart>()).UpdateItemQuantityAsync(7, 1, 3);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task RemoveItemAsync_ExistingItem_RemovesAndSaves()
    {
        var variant = TestEntities.CreateVariant(id: 1);
        var cart = TestEntities.CreateCart(lines: (variant, 2));

        await CreateSut(RepositoryMocks.For(cart)).RemoveItemAsync(7, 1);

        cart.Items.Should().BeEmpty();
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateNotesAsync_NoCart_CreatesCartWithNotes()
    {
        var carts = RepositoryMocks.For<Cart>();
        Cart? added = null;
        carts.Setup(x => x.AddAsync(It.IsAny<Cart>())).Callback<Cart>(x => added = x);

        await CreateSut(carts).UpdateNotesAsync(7, "Please call when you arrive");

        added!.Notes.Should().Be("Please call when you arrive");
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ClearAsync_NoCart_DoesNotSave()
    {
        await CreateSut(RepositoryMocks.For<Cart>()).ClearAsync(7);

        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ClearAsync_CartWithItems_ClearsAndSaves()
    {
        var cart = TestEntities.CreateCart(lines: (TestEntities.CreateVariant(id: 1), 2));
        cart.SetNotes("Gate code 1234");

        await CreateSut(RepositoryMocks.For(cart)).ClearAsync(7);

        cart.Items.Should().BeEmpty();
        cart.Notes.Should().BeNull();
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
