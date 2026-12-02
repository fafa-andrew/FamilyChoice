namespace Application.Features.Carts;

public sealed record CachedCart(IReadOnlyDictionary<int, int> QuantitiesByVariantId, string? Notes);
