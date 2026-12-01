using Domain.Entities.Products;
using Domain.Shared;

namespace Domain.Entities.Orders;

public sealed class OrderItem : LineItem
{
    private OrderItem() { }

    public int OrderId { get; private set; }
    public string ProductName { get; private set; } = null!;
    public UnitOfMeasure Unit { get; private set; }
    public long PackSize { get; private set; }
    public long UnitPricePesewas { get; private set; }

    public long TotalPesewas => checked(Quantity * UnitPricePesewas);

    public Order Order { get; private set; } = null!;

    internal static OrderItem Create(
        int productVariantId,
        string productName,
        UnitOfMeasure unit,
        long packSize,
        int quantity,
        long unitPricePesewas)
    {
        var item = new OrderItem();

        item.SetProductVariantId(productVariantId);
        item.SetProductName(productName);
        item.SetUnit(unit);
        item.SetPackSize(packSize);
        item.SetQuantity(quantity);
        item.SetUnitPrice(unitPricePesewas);

        return item;
    }

    private void SetProductName(string productName)
    {
        ProductName = Guard.AgainstBadString(
            productName,
            250,
            nameof(productName),
            Regexes.AlphaNumericRegex,
            "Product name is invalid.");
    }

    private void SetUnit(UnitOfMeasure unit)
    {
        if (!Enum.IsDefined(unit)) throw new ArgumentOutOfRangeException(nameof(unit));
        Unit = unit;
    }

    private void SetPackSize(long packSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(packSize);
        PackSize = packSize;
    }

    private void SetUnitPrice(long unitPricePesewas)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(unitPricePesewas);
        UnitPricePesewas = unitPricePesewas;
    }
}
