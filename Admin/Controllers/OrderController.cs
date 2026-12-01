using Application.Abstractions.Data;
using Application.Abstractions.Identity.Auth;
using Application.Features.Orders;
using Application.Features.Payments;
using Domain.Entities.Orders;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Vereyon.Web;

namespace Admin.Controllers;

public class OrderController(
    IFlashMessage flashMessage,
    IUserProvider userProvider,
    IOrderService orderService,
    IPaymentService paymentService)
    : BaseController(flashMessage, userProvider)
{
    public async Task<ActionResult> Index(OrderStatus? status, int? page, CancellationToken ct)
    {
        var result = await orderService.AllByPageAsync(
            q => q.ApplyStatusFilter(status).IncludeCustomer(),
            skip: page ?? 1);

        var counts = new Dictionary<OrderStatus, int>();
        foreach (var value in Enum.GetValues<OrderStatus>())
        {
            var statusPage = await orderService.AllByPageAsync(q => q.WhereStatus(value), take: 1);
            counts[value] = statusPage.TotalCount;
        }

        var openCount = Order.OpenStatuses.Sum(counts.GetValueOrDefault);

        ViewBag.Status = status;
        ViewBag.Counts = counts;
        ViewBag.OpenCount = openCount;

        return View(result.ToPagedList());
    }

    public async Task<ActionResult> Details(int id, CancellationToken ct)
    {
        try
        {
            var details = await orderService.GetDetailsAsync(id, ct);
            return View(details);
        }
        catch (RecordNotFoundException)
        {
            FlashError("That order no longer exists.");
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> ChangeStatus(int id, OrderStatusTrigger trigger, CancellationToken ct)
    {
        try
        {
            await orderService.ChangeStatusAsync(id, trigger, ct);
            FlashSuccess("Order updated.");
        }
        catch (Exception e) when (e is StateTransitionException or DomainException or InvalidOperationException)
        {
            FlashError(e.Message);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Refund(int id, int paymentId, CancellationToken ct)
    {
        try
        {
            await paymentService.MarkRefundedAsync(paymentId, ct);
            FlashSuccess("Payment marked as refunded.");
        }
        catch (Exception e) when (e is StateTransitionException or DomainException or InvalidOperationException)
        {
            FlashError(e.Message);
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}
