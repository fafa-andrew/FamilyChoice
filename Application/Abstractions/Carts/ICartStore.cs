using Application.Features.Carts;

namespace Application.Abstractions.Carts;

public interface ICartStore
{
    Task<CachedCart> GetAsync(CancellationToken ct = default);
    Task SaveAsync(CachedCart cart, CancellationToken ct = default);
    Task ClearAsync(CancellationToken ct = default);
}
