using Domain.Entities.Payments;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Payments;

public static class PaymentQueries
{
    public static IQueryable<Payment> IncludeOrder(this IQueryable<Payment> query) =>
        query.Include(x => x.Order);

    public static IQueryable<Payment> IncludeOrderAndCustomer(this IQueryable<Payment> query) =>
        query
            .IncludeOrder()
            .Include(x => x.Customer);

    public static IQueryable<Payment> WhereStatus(this IQueryable<Payment> query, PaymentStatus status) =>
        query.Where(x => x.Status == status);

    public static IQueryable<Payment> WhereSucceeded(this IQueryable<Payment> query) =>
        query.WhereStatus(PaymentStatus.Succeeded);

    public static IQueryable<Payment> WherePaidSince(this IQueryable<Payment> query, DateTime since) =>
        query.Where(x => x.CreatedOn >= since);

    public static async Task<IReadOnlyDictionary<DateOnly, long>> SumByDayAsync(
        this IQueryable<Payment> query,
        CancellationToken ct = default)
    {
        var totals = await query
            .GroupBy(x => x.CreatedOn.Date)
            .Select(g => new { Day = g.Key, Pesewas = g.Sum(x => x.AmountPesewas) })
            .ToListAsync(ct);

        return totals.ToDictionary(x => DateOnly.FromDateTime(x.Day), x => x.Pesewas);
    }

    public static IQueryable<Payment> ApplyFilter(this IQueryable<Payment> query, PaymentStatus? status, string? search)
    {
        if (status is { } value) query = query.WhereStatus(value);

        var term = search?.Trim();
        if (string.IsNullOrEmpty(term)) return query;

        var lowerTerm = term.ToLower();
        var phoneTerm = PhoneNumberNormalizer.NormalizeFragment(term);

        return query.Where(x =>
            x.Order.OrderNumber.Contains(lowerTerm, StringComparison.CurrentCultureIgnoreCase) ||
            (x.ProviderReference != null && x.ProviderReference.ToLower().Contains(lowerTerm)) ||
            (x.PayerPhone != null && phoneTerm != null && x.PayerPhone.Contains(phoneTerm)));
    }
}
