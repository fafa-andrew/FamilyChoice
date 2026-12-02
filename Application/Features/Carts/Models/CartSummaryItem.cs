namespace Application.Features.Carts;

public sealed record CartSummaryItem(
    int ProductVariantId,
    string ProductName,
    string SizeLabel,
    int Quantity,
    string UnitPriceLabel,
    string TotalPriceLabel,
    bool IsAvailable);
