using Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Carts;

public static class CartQueries
{
    public static IQueryable<Cart> WhereCustomer(this IQueryable<Cart> query, int customerId) =>
        query.Where(x => x.CustomerId == customerId);

    public static IQueryable<Cart> IncludeItemsWithProducts(this IQueryable<Cart> query) =>
        query
            .Include(x => x.Items)
            .ThenInclude(x => x.ProductVariant)
            .ThenInclude(x => x.Product);
}
