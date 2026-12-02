using System.Globalization;
using Application.Abstractions.Carts;
using Application.Abstractions.Data.Repositories;
using Application.Features.Products;
using Application.Shared;
using Domain.DI;
using Domain.Entities.Orders;
using Domain.Entities.Products;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Carts;

public interface ICachedCartService
{
    Task<CachedCart> GetAsync(CancellationToken ct = default);
    Task<CartSummary> GetSummaryAsync(CancellationToken ct = default);
    Task<string> AddItemAsync(int productVariantId, int quantity, CancellationToken ct = default);
    Task UpdateItemQuantityAsync(int productVariantId, int quantity, CancellationToken ct = default);
    Task DecreaseItemAsync(int productVariantId, CancellationToken ct = default);
    Task RemoveItemAsync(int productVariantId, CancellationToken ct = default);
    Task UpdateNotesAsync(string? notes, CancellationToken ct = default);
    Task ClearAsync(CancellationToken ct = default);
}

[AutoRegister]
public sealed class CachedCartService(
    ICartStore cartStore,
    IBaseRepository<ProductVariant> productVariantRepository) : ICachedCartService
{
    public Task<CachedCart> GetAsync(CancellationToken ct = default) => cartStore.GetAsync(ct);

    public async Task<CartSummary> GetSummaryAsync(CancellationToken ct = default)
    {
        var cart = await cartStore.GetAsync(ct);
        var items = new List<CartSummaryItem>();
        if (cart.QuantitiesByVariantId.Count == 0) return BuildSummary(items, cart.Notes, 0, false);

        var variantIds = cart.QuantitiesByVariantId.Keys.ToArray();
        var query = productVariantRepository.All(LoadVariants);
        var variantsById = await query.ToDictionaryAsync(x => x.Id, ct);
        long subtotalPesewas = 0;
        var hasUnavailableItems = false;

        foreach (var (variantId, quantity) in cart.QuantitiesByVariantId)
        {
            if (!variantsById.TryGetValue(variantId, out var variant))
            {
                var missingItem = new CartSummaryItem(
                    variantId,
                    "Unavailable product",
                    CategoryIconResolver.DefaultIconPath,
                    "Size unavailable",
                    quantity,
                    "—",
                    "—",
                    false);

                items.Add(missingItem);
                hasUnavailableItems = true;
                continue;
            }

            var isAvailable = variant is {IsAvailable: true, Product.IsActive: true};
            var lineTotalPesewas = isAvailable ? checked(variant.PricePesewas * quantity) : 0;

            subtotalPesewas = checked(subtotalPesewas + lineTotalPesewas);
            hasUnavailableItems |= !isAvailable;

            var item = BuildSummaryItem(variant, quantity, isAvailable, lineTotalPesewas);
            items.Add(item);
        }

        return BuildSummary(items, cart.Notes, subtotalPesewas, hasUnavailableItems);

        IQueryable<ProductVariant> LoadVariants(IQueryable<ProductVariant> variants)
        {
            var matching = variants.WhereVariantIds(variantIds);
            return matching.IncludeProduct();
        }
    }

    public async Task<string> AddItemAsync(int productVariantId, int quantity, CancellationToken ct = default)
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
        return variant.Product.Name;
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

    public async Task DecreaseItemAsync(int productVariantId, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productVariantId);

        var cart = await cartStore.GetAsync(ct);
        var quantities = CopyQuantities(cart);
        if (!quantities.TryGetValue(productVariantId, out var quantity))
            throw new InvalidOperationException("Cart item does not exist.");

        if (quantity > 1) quantities[productVariantId] = quantity - 1;
        else quantities.Remove(productVariantId);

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

        var updated = cart with {QuantitiesByVariantId = quantities};
        await cartStore.SaveAsync(updated, ct);
    }

    public async Task UpdateNotesAsync(string? notes, CancellationToken ct = default)
    {
        var normalizedNotes = Guard.AgainstBadOptionalString(
            notes, 
            2000, 
            nameof(notes),
            Regexes.AlphaNumericRegex,
            "Notes are invalid.");

        var cart = await cartStore.GetAsync(ct);
        var updated = cart with { Notes = normalizedNotes };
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

    private static CartSummaryItem BuildSummaryItem(ProductVariant variant, int quantity, bool isAvailable, long lineTotalPesewas)
    {
        var unitLabel = variant.Unit switch
        {
            UnitOfMeasure.Kg => "kg",
            UnitOfMeasure.Gram => "g",
            UnitOfMeasure.Litre => "L",
            _ => variant.Unit.GetDisplayName(doPascalSpacing: true)
        };

        var packSizeLabel = variant.PackSize.ToString(CultureInfo.InvariantCulture);
        var sizeLabel = $"{packSizeLabel} {unitLabel}";
        var unitPriceLabel = MoneyFormatter.Format(variant.PricePesewas);
        var totalPriceLabel = isAvailable ? MoneyFormatter.Format(lineTotalPesewas) : "—";
        var iconPath = CategoryIconResolver.PathFor(variant.Product.Category);

        return new CartSummaryItem(
            variant.Id,
            variant.Product.Name,
            iconPath,
            sizeLabel,
            quantity,
            unitPriceLabel,
            totalPriceLabel,
            isAvailable);
    }

    private static CartSummary BuildSummary(
        IReadOnlyList<CartSummaryItem> items,
        string? notes,
        long subtotalPesewas,
        bool hasUnavailableItems)
    {
        var deliveryFeePesewas = DeliveryFeeCalculator.Calculate(subtotalPesewas);
        var totalPesewas = checked(subtotalPesewas + deliveryFeePesewas);
        var subtotalLabel = MoneyFormatter.Format(subtotalPesewas);
        var deliveryFeeLabel = MoneyFormatter.Format(deliveryFeePesewas);
        var totalLabel = MoneyFormatter.Format(totalPesewas);

        return new CartSummary(items, notes, subtotalLabel, deliveryFeeLabel, totalLabel, hasUnavailableItems);
    }

    private static void ValidateQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(quantity, 1000);
    }
}
