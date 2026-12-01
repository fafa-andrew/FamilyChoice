using Domain.Entities.Orders;
using Domain.Entities.Products;
using Domain.Shared;

namespace Domain.Tests.Helpers;

public static class TestEntities
{
    public static T WithId<T>(this T entity, int id) where T : BaseEntity
    {
        var idProperty = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
        idProperty!.SetValue(entity, id);

        return entity;
    }

    public static Product CreateProduct(string name = "Gari", int id = 10)
    {
        var product = Product.Create(name, Category.Staples);
        return product.WithId(id);
    }

    public static ProductVariant CreateVariant(
        int id = 1,
        string sku = "GARI-5KG",
        UnitOfMeasure unit = UnitOfMeasure.Kg,
        long packSize = 5,
        long pricePesewas = 12000,
        Product? product = null)
    {
        var owner = product ?? CreateProduct();
        var variant = owner.AddVariant(sku, unit, packSize, pricePesewas).WithId(id);

        var productProperty = typeof(ProductVariant).GetProperty(nameof(ProductVariant.Product));
        productProperty!.SetValue(variant, owner);

        return variant;
    }

    public static Order CreateOrder(
        long deliveryFeePesewas = 1500,
        params (ProductVariant Variant, int Quantity)[] lines)
    {
        var orderLines = lines.Length > 0 ? lines : [(CreateVariant(), 2)];

        return Order.Create(
            "FC-20261130-7K3QX",
            customerId: 7,
            location: "East Legon, Accra",
            landmark: "Near the Shell station",
            phoneNumber: "024 412 3456",
            deliveryFeePesewas,
            notes: null,
            orderLines);
    }
}
