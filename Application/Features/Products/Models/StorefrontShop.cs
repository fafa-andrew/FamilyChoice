using Domain.Entities.Products;

namespace Application.Features.Products;

public sealed record StorefrontShop(
    string? Search,
    Category? SelectedCategory,
    IReadOnlyDictionary<Category, string> Categories,
    IReadOnlyList<StorefrontProduct> Products);
