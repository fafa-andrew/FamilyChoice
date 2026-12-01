using Domain.Entities.Customers;
using Domain.Entities.Orders;
using Domain.Entities.Products;
using Domain.Shared;

namespace Application.Tests.Helpers;

public static class TestEntities
{
    public static T WithId<T>(this T entity, int id) where T : BaseEntity
    {
        var idProperty = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
        idProperty!.SetValue(entity, id);

        return entity;
    }

    public static Customer CreateCustomer(int id = 7, int userId = 3)
    {
        var customer = Customer.Create(userId, "Ama", "Mensah", "East Legon, Accra", "Near the Shell station");
        return customer.WithId(id);
    }

    public static Product CreateProduct(string name = "Gari", int id = 10)
    {
        var product = Product.Create(name, Category.Staples);
        return product.WithId(id);
    }

    public static ProductVariant CreateVariant(
        int id = 1,
        string sku = "GARI-5KG",
        long packSize = 5,
        long pricePesewas = 12000,
        Product? product = null)
    {
        var owner = product ?? CreateProduct();
        var variant = owner.AddVariant(sku, UnitOfMeasure.Kg, packSize, pricePesewas).WithId(id);

        var productProperty = typeof(ProductVariant).GetProperty(nameof(ProductVariant.Product));
        productProperty!.SetValue(variant, owner);

        return variant;
    }

    public static Cart CreateCart(int customerId = 7, int id = 20, params (ProductVariant Variant, int Quantity)[] lines)
    {
        var cart = Cart.Create(customerId).WithId(id);
        foreach (var (variant, quantity) in lines)
            cart.AddItem(variant, quantity);

        var itemProperty = typeof(LineItem).GetProperty(nameof(LineItem.ProductVariant));
        foreach (var item in cart.Items)
        {
            var variant = lines.First(x => x.Variant.Id == item.ProductVariantId).Variant;
            itemProperty!.SetValue(item, variant);
        }

        return cart;
    }

    public static Order CreateOrder(int id = 57, int customerId = 7, long deliveryFeePesewas = 1500)
    {
        var variant = CreateVariant();
        var order = Order.Create(
            "FC-20261130-7K3QX",
            customerId,
            "East Legon, Accra",
            null,
            "0244123456",
            deliveryFeePesewas,
            null,
            [(variant, 2)]);

        return order.WithId(id);
    }
}
