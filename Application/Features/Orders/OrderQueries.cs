using Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Orders;

public static class OrderQueries
{
    public static IQueryable<Order> WhereOpen(this IQueryable<Order> query) =>
        query.Where(x => Order.OpenStatuses.Contains(x.Status));

    public static IQueryable<Order> WhereStatus(this IQueryable<Order> query, OrderStatus status) =>
        query.Where(x => x.Status == status);

    public static IQueryable<Order> WhereCustomer(this IQueryable<Order> query, int customerId) =>
        query.Where(x => x.CustomerId == customerId);

    public static IQueryable<Order> WhereNotRefunded(this IQueryable<Order> query) =>
        query.Where(x => x.Status != OrderStatus.Refunded);

    public static IQueryable<Order> WherePlacedSince(this IQueryable<Order> query, DateTime since) =>
        query.Where(x => x.CreatedOn >= since);

    public static IQueryable<Order> OrderByNewest(this IQueryable<Order> query) =>
        query.OrderByDescending(x => x.CreatedOn);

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
