using Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Products;

public static class ProductQueries
{
    public static IQueryable<Product> IncludeVariants(this IQueryable<Product> query) =>
        query.Include(x => x.Variants);

    public static IQueryable<ProductVariant> IncludeProduct(this IQueryable<ProductVariant> query) =>
        query.Include(x => x.Product);

    public static IQueryable<Product> ApplyFilter(this IQueryable<Product> query, Category? category, string? search)
    {
        if (category is { } value) query = query.Where(x => x.Category == value);

        var term = search?.Trim().ToLower();
        if (string.IsNullOrEmpty(term)) return query;

        return query.Where(x =>
            x.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
            (x.LocalName != null && x.LocalName.ToLower().Contains(term)));
    }
}
