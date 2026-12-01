using System.Diagnostics;
using Application.Features.Products;
using Domain.Entities.Products;
using Microsoft.AspNetCore.Mvc;
using Website.Models;

namespace Website.Controllers;

public class HomeController(IStorefrontProductService storefrontProductService) : Controller
{
    public async Task<ActionResult> Index(string? search, Category? category)
    {
        var shop = await storefrontProductService.GetShopAsync(search, category);
        return View(shop);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel {RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier});
    }
}
