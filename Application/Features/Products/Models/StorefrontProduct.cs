namespace Application.Features.Products;

public sealed record StorefrontProduct(
    int Id,
    string Name,
    string? LocalName,
    string CategoryLabel,
    string IconPath,
    IReadOnlyList<StorefrontProductVariant> Variants);
