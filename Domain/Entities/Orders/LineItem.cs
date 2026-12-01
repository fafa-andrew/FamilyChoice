using Domain.Entities.Products;
using Domain.Shared;

namespace Domain.Entities.Orders;

public abstract class LineItem : BaseEntity
{
    public int ProductVariantId { get; private set; }
    public int Quantity { get; private set; }

    public ProductVariant ProductVariant { get; private set; } = null!;

    internal void SetQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        Quantity = quantity;
    }

    protected void SetProductVariantId(int productVariantId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productVariantId);
        ProductVariantId = productVariantId;
    }
}
