namespace Application.Features.Carts;

public sealed record CartSummary(
    IReadOnlyList<CartSummaryItem> Items,
    string? Notes,
    string SubtotalLabel,
    string DeliveryFeeLabel,
    string TotalLabel,
    string? AmountToFreeDeliveryLabel,
    bool HasUnavailableItems)
{
    public int ItemCount => Items.Sum(x => x.Quantity);
}
