namespace Application.Features.Products;

public sealed record ProductCardVariant(
    int Id,
    string SizeLabel,
    string PriceLabel,
    int CartQuantity);
