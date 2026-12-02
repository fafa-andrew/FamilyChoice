using System.Globalization;
using Application.Features.Carts;
using Application.Shared;
using Domain.DI;
using Domain.Entities.Products;

namespace Application.Features.Products;

public interface IProductCatalogService
{
    Task<ShopCatalog> GetShopAsync(string? search = null, Category? category = null);
}

[AutoRegister]
public sealed class ProductCatalogService(
    IProductService productService,
    ICachedCartService cachedCartService) : IProductCatalogService
{
    public async Task<ShopCatalog> GetShopAsync(string? search = null, Category? category = null)
    {
        var normalizedSearch = search?.Trim();
        if (string.IsNullOrEmpty(normalizedSearch)) normalizedSearch = null;

        var products = await productService.AllAsync(ApplyCatalogQuery);
        var cart = await cachedCartService.GetAsync();
        var productsInAscendingOrder = products.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase);
        var cards = new List<ProductCard>();

        foreach (var product in productsInAscendingOrder)
        {
            var card = BuildProduct(product, cart.QuantitiesByVariantId);
            cards.Add(card);
        }

        var categoryLabels = new Dictionary<Category, string>();
        var categories = Enum.GetValues<Category>();
        foreach (var value in categories)
        {
            var label = value.GetDisplayName(doPascalSpacing: true);
            categoryLabels.Add(value, label);
        }

        return new ShopCatalog(normalizedSearch, category, categoryLabels, cards);

        IQueryable<Product> ApplyCatalogQuery(IQueryable<Product> query)
        {
            var available = query.WhereAvailableForPurchase();
            var filtered = available.ApplyFilter(category, normalizedSearch);
            return filtered.IncludeVariants();
        }
    }

    private static ProductCard BuildProduct(ProductDto product, IReadOnlyDictionary<int, int> cartQuantities)
    {
        var variants = new List<ProductCardVariant>();
        var orderedVariants = product.Variants
            .OrderBy(x => x.PricePesewas)
            .ThenBy(x => x.PackSize)
            .ThenBy(x => x.Id);

        foreach (var variant in orderedVariants)
        {
            if (!variant.IsAvailable) continue;

            var unitLabel = variant.Unit switch
            {
                UnitOfMeasure.Kg => "kg",
                UnitOfMeasure.Gram => "g",
                UnitOfMeasure.Litre => "L",
                _ => variant.Unit.GetDisplayName(doPascalSpacing: true)
            };
            var packSizeLabel = variant.PackSize.ToString(CultureInfo.InvariantCulture);
            var sizeLabel = $"{packSizeLabel} {unitLabel}";
            var priceLabel = MoneyFormatter.Format(variant.PricePesewas);
            var cartQuantity = cartQuantities.GetValueOrDefault(variant.Id);
            var size = new ProductCardVariant(variant.Id, sizeLabel, priceLabel, cartQuantity);
            variants.Add(size);
        }

        var categoryLabel = product.Category.GetDisplayName(doPascalSpacing: true);
        var iconPath = CategoryIconResolver.PathFor(product.Category);

        return new ProductCard(
            product.Id,
            product.Name,
            product.LocalName,
            categoryLabel,
            iconPath,
            variants);
    }
}
