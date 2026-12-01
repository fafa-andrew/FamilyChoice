using Domain.Entities.Payments;
using Domain.Shared;

namespace Application.Features.Payments;

public sealed record PaymentFilter(PaymentStatus? Status, string? Search)
{
    public IQueryable<Payment> Apply(IQueryable<Payment> query)
    {
        if (Status is { } status) query = query.Where(x => x.Status == status);

        var term = Search?.Trim();
        if (string.IsNullOrEmpty(term)) return query;

        var lowerTerm = term.ToLower();
        var phoneTerm = PhoneNumberNormalizer.NormalizeFragment(term);

        return query.Where(x =>
            x.Order.OrderNumber.ToLower().Contains(lowerTerm) ||
            (x.ProviderReference != null && x.ProviderReference.ToLower().Contains(lowerTerm)) ||
            (x.PayerPhone != null && phoneTerm != null && x.PayerPhone.Contains(phoneTerm)));
    }
}
