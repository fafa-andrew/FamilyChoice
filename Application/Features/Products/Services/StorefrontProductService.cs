using System.Globalization;
using Application.Shared;
using Domain.DI;
using Domain.Entities.Products;

namespace Application.Features.Products;

public interface IStorefrontProductService
{
    Task<StorefrontShop> GetShopAsync(string? search = null, Category? category = null);
}

[AutoRegister]
public sealed class StorefrontProductService(IProductService productService) : IStorefrontProductService
{
    public async Task<StorefrontShop> GetShopAsync(string? search = null, Category? category = null)
    {
        var normalizedSearch = search?.Trim();
        if (string.IsNullOrEmpty(normalizedSearch)) normalizedSearch = null;

        var products = await productService.AllAsync(ApplyStorefrontQuery);
        var productsInAscendingOrder = products.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase);
        var cards = new List<StorefrontProduct>();

        foreach (var product in productsInAscendingOrder)
        {
            var card = BuildProduct(product);
            cards.Add(card);
        }

        var categoryLabels = new Dictionary<Category, string>();
        var categories = Enum.GetValues<Category>();
        foreach (var value in categories)
        {
            var label = value.GetDisplayName(doPascalSpacing: true);
            categoryLabels.Add(value, label);
        }

        return new StorefrontShop(normalizedSearch, category, categoryLabels, cards);

        IQueryable<Product> ApplyStorefrontQuery(IQueryable<Product> query)
        {
            var available = query.WhereAvailableForPurchase();
            var filtered = available.ApplyFilter(category, normalizedSearch);
            return filtered.IncludeVariants();
        }
    }

    private static StorefrontProduct BuildProduct(ProductDto product)
    {
        var variants = new List<StorefrontProductVariant>();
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
            var size = new StorefrontProductVariant(variant.Id, sizeLabel, priceLabel);
            variants.Add(size);
        }

        var categoryLabel = product.Category.GetDisplayName(doPascalSpacing: true);
        var iconPath = product.Category switch
        {
            Category.Proteins => "~/images/products/fish.svg",
            Category.Vegetables => "~/images/products/leaf.svg",
            Category.GrainsAndNuts => "~/images/products/sack.svg",
            Category.Staples => "~/images/products/yam.svg",
            Category.Spices => "~/images/products/spice.svg",
            Category.Oils => "~/images/products/bottle.svg",
            _ => "~/images/products/sack.svg"
        };

        return new StorefrontProduct(
            product.Id,
            product.Name,
            product.LocalName,
            categoryLabel,
            iconPath,
            variants);
    }
}
