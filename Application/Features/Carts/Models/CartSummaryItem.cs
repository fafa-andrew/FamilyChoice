namespace Application.Features.Carts;

public sealed record CartSummaryItem(
    int ProductVariantId,
    string ProductName,
    string IconPath,
    string SizeLabel,
    int Quantity,
    string UnitPriceLabel,
    string TotalPriceLabel,
    bool IsAvailable);
