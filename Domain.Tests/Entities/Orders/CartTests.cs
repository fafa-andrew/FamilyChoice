using Domain.Entities.Orders;
using Domain.Entities.Products;
using Domain.Exceptions;
using Domain.Tests.Helpers;

namespace Domain.Tests.Entities.Orders;

public class CartTests
{
    [Fact]
    public void Create_ValidCustomer_StartsEmpty()
    {
        var cart = Cart.Create(7);

        Assert.Equal(7, cart.CustomerId);
        Assert.Empty(cart.Items);
        Assert.Null(cart.Notes);
    }

    [Fact]
    public void Create_CustomerIdZero_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Cart.Create(0));
    }

    [Fact]
    public void AddItem_NewVariant_AddsLine()
    {
        var cart = Cart.Create(7);
        var variant = TestEntities.CreateVariant(id: 1);

        cart.AddItem(variant, 2);

        var item = Assert.Single(cart.Items);
        Assert.Equal(1, item.ProductVariantId);
        Assert.Equal(2, item.Quantity);
    }

    [Fact]
    public void AddItem_VariantAlreadyInCart_AddsToQuantity()
    {
        var cart = Cart.Create(7);
        var variant = TestEntities.CreateVariant(id: 1);
        cart.AddItem(variant, 2);

        cart.AddItem(variant, 3);

        var item = Assert.Single(cart.Items);
        Assert.Equal(5, item.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_QuantityNotPositive_Throws(int quantity)
    {
        var cart = Cart.Create(7);
        var variant = TestEntities.CreateVariant();

        Assert.Throws<ArgumentOutOfRangeException>(() => cart.AddItem(variant, quantity));
    }

    [Fact]
    public void AddItem_UnavailableVariant_ThrowsDomainException()
    {
        var product = TestEntities.CreateProduct();
        var variant = TestEntities.CreateVariant(product: product);
        product.MarkVariantUnavailable(variant.Sku);
        var cart = Cart.Create(7);

        Assert.Throws<DomainException>(() => cart.AddItem(variant, 1));
    }

    [Fact]
    public void AddItem_InactiveProduct_ThrowsDomainException()
    {
        var product = TestEntities.CreateProduct();
        var variant = TestEntities.CreateVariant(product: product);
        product.Deactivate();
        var cart = Cart.Create(7);

        Assert.Throws<DomainException>(() => cart.AddItem(variant, 1));
    }

    [Fact]
    public void AddItem_ProductNotLoaded_ThrowsInvalidOperationException()
    {
        var product = Product.Create("Gari", Category.Staples);
        var variant = product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000).WithId(1);
        var cart = Cart.Create(7);

        Assert.Throws<InvalidOperationException>(() => cart.AddItem(variant, 1));
    }

    [Fact]
    public void UpdateItemQuantity_ExistingLine_SetsQuantity()
    {
        var cart = Cart.Create(7);
        cart.AddItem(TestEntities.CreateVariant(id: 1), 2);

        cart.UpdateItemQuantity(1, 6);

        Assert.Equal(6, Assert.Single(cart.Items).Quantity);
    }

    [Fact]
    public void UpdateItemQuantity_Zero_Throws()
    {
        var cart = Cart.Create(7);
        cart.AddItem(TestEntities.CreateVariant(id: 1), 2);

        Assert.Throws<ArgumentOutOfRangeException>(() => cart.UpdateItemQuantity(1, 0));
    }

    [Fact]
    public void RemoveItem_ExistingLine_RemovesIt()
    {
        var cart = Cart.Create(7);
        cart.AddItem(TestEntities.CreateVariant(id: 1), 2);

        cart.RemoveItem(1);

        Assert.Empty(cart.Items);
    }

    [Fact]
    public void RemoveItem_UnknownVariant_ThrowsInvalidOperationException()
    {
        var cart = Cart.Create(7);

        Assert.Throws<InvalidOperationException>(() => cart.RemoveItem(99));
    }

    [Fact]
    public void SetNotes_Blank_StoresNull()
    {
        var cart = Cart.Create(7);

        cart.SetNotes("  ");

        Assert.Null(cart.Notes);
    }

    [Fact]
    public void ClearItems_WithItemsAndNotes_ClearsBoth()
    {
        var cart = Cart.Create(7);
        cart.AddItem(TestEntities.CreateVariant(id: 1), 2);
        cart.SetNotes("Deliver to my office gate");

        cart.ClearItems();

        Assert.Empty(cart.Items);
        Assert.Null(cart.Notes);
    }
}
