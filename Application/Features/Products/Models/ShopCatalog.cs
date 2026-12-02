using Domain.Entities.Products;

namespace Application.Features.Products;

public sealed record ShopCatalog(
    string? Search,
    Category? SelectedCategory,
    IReadOnlyDictionary<Category, string> Categories,
    IReadOnlyList<ProductCard> Products);
