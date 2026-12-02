using Application.Abstractions.Carts;
using Application.Abstractions.Data.Repositories;
using Application.Features.Products;
using Domain.DI;
using Domain.Entities.Products;
using Domain.Shared;

namespace Application.Features.Carts;

public interface ICachedCartService
{
    Task<CachedCart> GetAsync(CancellationToken ct = default);
    Task AddItemAsync(int productVariantId, int quantity, CancellationToken ct = default);
    Task UpdateItemQuantityAsync(int productVariantId, int quantity, CancellationToken ct = default);
    Task RemoveItemAsync(int productVariantId, CancellationToken ct = default);
    Task SetNotesAsync(string? notes, CancellationToken ct = default);
    Task ClearAsync(CancellationToken ct = default);
}

[AutoRegister]
public sealed class CachedCartService(
    ICartStore cartStore,
    IBaseRepository<ProductVariant> productVariantRepository) : ICachedCartService
{
    public Task<CachedCart> GetAsync(CancellationToken ct = default) => cartStore.GetAsync(ct);

    public async Task AddItemAsync(int productVariantId, int quantity, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productVariantId);
        ValidateQuantity(quantity);

        var variant = await GetOrderableVariantAsync(productVariantId, ct);
        var cart = await cartStore.GetAsync(ct);
        var quantities = CopyQuantities(cart);
        var existingQuantity = quantities.GetValueOrDefault(variant.Id);
        var newQuantity = checked(existingQuantity + quantity);
        
        ValidateQuantity(newQuantity);
        quantities[variant.Id] = newQuantity;

        var updated = cart with {QuantitiesByVariantId = quantities};
        await cartStore.SaveAsync(updated, ct);
    }

    public async Task UpdateItemQuantityAsync(int productVariantId, int quantity, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productVariantId);
        ValidateQuantity(quantity);

        var cart = await cartStore.GetAsync(ct);
        if (!cart.QuantitiesByVariantId.ContainsKey(productVariantId))
            throw new InvalidOperationException("Cart item does not exist.");

        await GetOrderableVariantAsync(productVariantId, ct);
        var quantities = CopyQuantities(cart);
        quantities[productVariantId] = quantity;

        var updated = cart with {QuantitiesByVariantId = quantities};
        await cartStore.SaveAsync(updated, ct);
    }

    public async Task RemoveItemAsync(int productVariantId, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productVariantId);

        var cart = await cartStore.GetAsync(ct);
        var quantities = CopyQuantities(cart);
        if (!quantities.Remove(productVariantId))
            throw new InvalidOperationException("Cart item does not exist.");

        var updated = new CachedCart(quantities, cart.Notes);
        await cartStore.SaveAsync(updated, ct);
    }

    public async Task SetNotesAsync(string? notes, CancellationToken ct = default)
    {
        var normalizedNotes = string.IsNullOrWhiteSpace(notes)
            ? null
            : Guard.AgainstBadString(notes, 2000, nameof(notes), Regexes.AlphaNumericRegex, "Notes are invalid.");

        var cart = await cartStore.GetAsync(ct);
        var quantities = CopyQuantities(cart);
        var updated = new CachedCart(quantities, normalizedNotes);
        await cartStore.SaveAsync(updated, ct);
    }

    public Task ClearAsync(CancellationToken ct = default) => cartStore.ClearAsync(ct);

    private async Task<ProductVariant> GetOrderableVariantAsync(int productVariantId, CancellationToken ct)
    {
        var variant = await productVariantRepository.GetAsync(productVariantId, false, q => q.IncludeProduct(), ct);
        variant.EnsureCanBeOrdered();
        return variant;
    }

    private static Dictionary<int, int> CopyQuantities(CachedCart cart) =>
        cart.QuantitiesByVariantId.ToDictionary(x => x.Key, x => x.Value);

    private static void ValidateQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(quantity, 1000);
    }
}
