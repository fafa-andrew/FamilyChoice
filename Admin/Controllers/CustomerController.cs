using Application.Abstractions.Data;
using Application.Abstractions.Identity.Auth;
using Application.Features.Customers;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Vereyon.Web;

namespace Admin.Controllers;

public class CustomerController(
    IFlashMessage flashMessage,
    IUserProvider userProvider,
    ICustomerService customerService)
    : BaseController(flashMessage, userProvider)
{
    public async Task<ActionResult> Index(string? search, int? page)
    {
        var result = await customerService.AllByPageAsync(q => q.ApplySearch(search), skip: page ?? 1);

        ViewBag.Search = search?.Trim();

        return View(result.ToPagedList());
    }

    public async Task<ActionResult> Details(int id, CancellationToken ct)
    {
        try
        {
            var details = await customerService.GetDetailsAsync(id, ct);
            return View(details);
        }
        catch (RecordNotFoundException)
        {
            FlashError("That customer no longer exists.");
            return RedirectToAction(nameof(Index));
        }
    }
}
