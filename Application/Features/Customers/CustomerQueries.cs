using Domain.Entities.Customers;

namespace Application.Features.Customers;

public static class CustomerQueries
{
    public static IQueryable<Customer> ApplySearch(this IQueryable<Customer> query, string? search)
    {
        var term = search?.Trim().ToLower();
        if (string.IsNullOrEmpty(term)) return query;

        return query.Where(x =>
            (x.FirstName + " " + x.LastName).Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
            x.Location.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
            (x.Landmark != null && x.Landmark.ToLower().Contains(term)));
    }
}
