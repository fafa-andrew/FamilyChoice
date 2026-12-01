using Application.Abstractions.Identity.Auth;
using Application.Features.Dashboard;
using Microsoft.AspNetCore.Mvc;
using Vereyon.Web;

namespace Admin.Controllers;

public class HomeController(
    IFlashMessage flashMessage,
    IUserProvider userProvider,
    IDashboardService dashboardService)
    : BaseController(flashMessage, userProvider)
{
    public async Task<ActionResult> Index(CancellationToken ct)
    {
        var summary = await dashboardService.GetSummaryAsync(ct);
        return View(summary);
    }
}
