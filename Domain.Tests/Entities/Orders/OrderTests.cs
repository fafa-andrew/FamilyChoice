using Domain.Entities.Orders;
using Domain.Entities.Products;
using Domain.Exceptions;
using Domain.Tests.Helpers;

namespace Domain.Tests.Entities.Orders;

public class OrderTests
{
    [Fact]
    public void Create_ValidLines_StartsInProgress()
    {
        var order = TestEntities.CreateOrder();

        Assert.Equal(OrderStatus.InProgress, order.Status);
        Assert.Equal(7, order.CustomerId);
    }

    [Fact]
    public void Create_ValidLines_CalculatesTotals()
    {
        var gari = TestEntities.CreateVariant(id: 1, pricePesewas: 12000);
        var rice = TestEntities.CreateVariant(
            id: 2,
            sku: "RICE-5KG",
            pricePesewas: 15000,
            product: TestEntities.CreateProduct("Rice", 11));

        var order = TestEntities.CreateOrder(1500, (gari, 2), (rice, 1));

        Assert.Equal(39000, order.SubtotalPesewas);
        Assert.Equal(1500, order.DeliveryFeePesewas);
        Assert.Equal(40500, order.TotalPesewas);
    }

    [Fact]
    public void Create_ValidLines_CopiesVariantDetailsOntoItems()
    {
        var variant = TestEntities.CreateVariant(id: 4, unit: UnitOfMeasure.Kg, packSize: 5, pricePesewas: 12000);

        var order = TestEntities.CreateOrder(1500, (variant, 2));

        var item = Assert.Single(order.Items);
        Assert.Equal(4, item.ProductVariantId);
        Assert.Equal("Gari", item.ProductName);
        Assert.Equal(UnitOfMeasure.Kg, item.Unit);
        Assert.Equal(5, item.PackSize);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(12000, item.UnitPricePesewas);
        Assert.Equal(24000, item.TotalPesewas);
    }

    [Fact]
    public void Create_LaterPriceChange_DoesNotChangeOrder()
    {
        var product = TestEntities.CreateProduct();
        var variant = TestEntities.CreateVariant(pricePesewas: 12000, product: product);
        var order = TestEntities.CreateOrder(1500, (variant, 2));

        product.UpdateVariantPrice(variant.Sku, 20000);

        Assert.Equal(12000, Assert.Single(order.Items).UnitPricePesewas);
        Assert.Equal(25500, order.TotalPesewas);
    }

    [Fact]
    public void Create_PhoneWithSpaces_StoresNormalisedNumber()
    {
        var order = TestEntities.CreateOrder();

        Assert.Equal("233244123456", order.PhoneNumber);
    }

    [Fact]
    public void Create_NoLines_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => Order.Create(
            "FC-1", 7, "Osu", null, "0244123456", 0, null, []));
    }

    [Fact]
    public void Create_NegativeDeliveryFee_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TestEntities.CreateOrder(-1));
    }

    [Fact]
    public void Create_SameVariantTwice_ThrowsInvalidOperationException()
    {
        var variant = TestEntities.CreateVariant(id: 1);

        Assert.Throws<InvalidOperationException>(() => TestEntities.CreateOrder(1500, (variant, 1), (variant, 2)));
    }

    [Fact]
    public void Create_UnavailableVariant_ThrowsDomainException()
    {
        var product = TestEntities.CreateProduct();
        var variant = TestEntities.CreateVariant(product: product);
        product.MarkVariantUnavailable(variant.Sku);

        Assert.Throws<DomainException>(() => TestEntities.CreateOrder(1500, (variant, 1)));
    }

    [Fact]
    public void Create_InvalidPhone_Throws()
    {
        var variant = TestEntities.CreateVariant();

        Assert.Throws<ArgumentException>(() => Order.Create(
            "FC-1", 7, "Osu", null, "+1 212 555 1234", 0, null, [(variant, 1)]));
    }
}
