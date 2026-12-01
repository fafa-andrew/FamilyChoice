namespace Domain.Entities.Orders;

public sealed class CartItem : LineItem
{
    private CartItem() { }

    public int CartId { get; private set; }
    public Cart Cart { get; private set; } = null!;

    internal static CartItem Create(int productVariantId, int quantity)
    {
        var item = new CartItem();

        item.SetProductVariantId(productVariantId);
        item.SetQuantity(quantity);

        return item;
    }
}
