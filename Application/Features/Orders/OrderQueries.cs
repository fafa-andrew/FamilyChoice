using Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Orders;

public static class OrderQueries
{
    public static IQueryable<Order> WhereOpen(this IQueryable<Order> query) =>
        query.Where(x => Order.OpenStatuses.Contains(x.Status));

    public static IQueryable<Order> WhereStatus(this IQueryable<Order> query, OrderStatus status) =>
        query.Where(x => x.Status == status);

    public static IQueryable<Order> ApplyStatusFilter(this IQueryable<Order> query, OrderStatus? status) =>
        status is { } value ? query.WhereStatus(value) : query.WhereOpen();

    public static IQueryable<Order> IncludeCustomer(this IQueryable<Order> query) =>
        query.Include(x => x.Customer);

    public static IQueryable<Order> IncludeItems(this IQueryable<Order> query) =>
        query.Include(x => x.Items);

    public static IQueryable<Order> IncludeDetails(this IQueryable<Order> query) =>
        query
            .IncludeCustomer()
            .IncludeItems()
            .Include(x => x.Payments);
}
