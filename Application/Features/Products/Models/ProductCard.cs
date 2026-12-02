namespace Application.Features.Products;

public sealed record ProductCard(
    int Id,
    string Name,
    string? LocalName,
    string CategoryLabel,
    string IconPath,
    IReadOnlyList<ProductCardVariant> Variants);
