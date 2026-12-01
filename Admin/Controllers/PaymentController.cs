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
        var filter = new PaymentFilter(status, search);
        var result = await paymentService.AllByPageAsync(
            q => filter.Apply(q)
                .Include(x => x.Order)
                .Include(x => x.Customer),
            skip: page ?? 1);

        var summary = await paymentService.GetSummaryAsync(ct);

        ViewBag.Status = status;
        ViewBag.Search = search?.Trim();
        ViewBag.Summary = summary;

        return View(result.ToPagedList());
    }
}
