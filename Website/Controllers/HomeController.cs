using System.Diagnostics;
using Application.Features.Products;
using Domain.Entities.Products;
using Microsoft.AspNetCore.Mvc;
using Website.Models;

namespace Website.Controllers;

public class HomeController(IProductCatalogService productCatalogService) : Controller
{
    public async Task<ActionResult> Index(string? search, Category? category)
    {
        var shop = await productCatalogService.GetShopAsync(search, category);
        return View(shop);
    }

    public async Task<ActionResult> ShopResults(string? search, Category? category)
    {
        var shop = await productCatalogService.GetShopAsync(search, category);
        return PartialView("_ShopResults", shop);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel {RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier});
    }
}
