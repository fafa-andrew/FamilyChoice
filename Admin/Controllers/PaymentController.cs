using Application.Abstractions.Identity.Auth;
using Application.Features.Payments;
using Domain.Entities.Payments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared;
using Vereyon.Web;

namespace Admin.Controllers;

public class PaymentController(
    IFlashMessage flashMessage,
    IUserProvider userProvider,
    IPaymentService paymentService)
    : BaseController(flashMessage, userProvider)
{
    public async Task<ActionResult> Index(PaymentStatus? status, string? search, int? page, CancellationToken ct)
    {
        var term = search?.Trim();
        var result = await paymentService.AllByPageAsync(
            q => ApplyFilters(q, status, term)
                .Include(x => x.Order)
                .Include(x => x.Customer),
            skip: page ?? 1);

        var summary = await paymentService.GetSummaryAsync(ct);

        ViewBag.Status = status;
        ViewBag.Search = term;
        ViewBag.Summary = summary;

        return View(result.ToPagedList());
    }

    private static IQueryable<Payment> ApplyFilters(IQueryable<Payment> query, PaymentStatus? status, string? term)
    {
        if (status is { } value) query = query.Where(x => x.Status == value);
        if (string.IsNullOrEmpty(term)) return query;

        var lowerTerm = term.ToLower();
        var phoneTerm = ToStoredPhoneFragment(term);

        return query.Where(x =>
            x.Order.OrderNumber.ToLower().Contains(lowerTerm) ||
            (x.ProviderReference != null && x.ProviderReference.ToLower().Contains(lowerTerm)) ||
            (x.PayerPhone != null && phoneTerm != null && x.PayerPhone.Contains(phoneTerm)));
    }

    private static string? ToStoredPhoneFragment(string term)
    {
        var digits = new string(term.Where(char.IsDigit).ToArray());
        if (digits.Length == 0) return null;

        return digits.StartsWith('0') ? "233" + digits[1..] : digits;
    }
}
