using Application.Abstractions.Data;
using Application.Features.Carts;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Website.Controllers;

[AllowAnonymous]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class CartController(ICachedCartService cachedCartService) : Controller
{
    [HttpGet]
    public async Task<ActionResult> Index(CancellationToken ct)
    {
        var summary = await cachedCartService.GetSummaryAsync(ct);
        return View(summary);
    }

    [HttpGet]
    public async Task<ActionResult> DrawerContent(CancellationToken ct)
    {
        var summary = await cachedCartService.GetSummaryAsync(ct);
        return PartialView("_Content", summary);
    }

    [HttpPost]
    public Task<ActionResult> Add(CartItemViewModel model, CancellationToken ct)
    {
        var action = () => cachedCartService.AddItemAsync(model.ProductVariantId, model.Quantity, ct);
        return RunAsync(action, "Item added to your basket.");
    }

    [HttpPost]
    public Task<ActionResult> UpdateQuantity(CartItemViewModel model, CancellationToken ct)
    {
        var action = () => cachedCartService.UpdateItemQuantityAsync(model.ProductVariantId, model.Quantity, ct);
        return RunAsync(action, "Quantity updated.");
    }

    [HttpPost]
    public Task<ActionResult> Remove(int productVariantId, CancellationToken ct)
    {
        var action = () => cachedCartService.RemoveItemAsync(productVariantId, ct);
        return RunAsync(action, "Item removed from your basket.");
    }

    [HttpPost]
    public Task<ActionResult> UpdateNotes(CartNotesViewModel model, CancellationToken ct)
    {
        var action = () => cachedCartService.UpdateNotesAsync(model.Notes, ct);
        return RunAsync(action, "Basket notes saved.");
    }

    [HttpPost]
    public Task<ActionResult> Clear(CancellationToken ct)
    {
        var action = () => cachedCartService.ClearAsync(ct);
        return RunAsync(action, "Your basket has been emptied.");
    }

    private async Task<ActionResult> RunAsync(Func<Task> action, string successMessage)
    {
        if (!ModelState.IsValid)
        {
            return Failure("Please check the quantities and notes, then try again.");
        }

        try
        {
            await action();
        }
        catch (RecordNotFoundException)
        {
            return Failure("That product is no longer available.");
        }
        catch (DomainException exception)
        {
            return Failure(exception.Message);
        }
        catch (ArgumentOutOfRangeException)
        {
            return Failure("Choose a quantity between 1 and 1,000.");
        }
        catch (ArgumentException)
        {
            return Failure("Enter valid notes of up to 2,000 characters.");
        }
        catch (InvalidOperationException)
        {
            return Failure("Your basket has changed. Refresh it and try again.");
        }

        return Success(successMessage);
    }

    private ActionResult Success(string message)
    {
        if (IsAjaxRequest()) return Json(new { success = true, message });

        TempData["CartSuccess"] = message;
        return RedirectToAction(nameof(Index));
    }

    private ActionResult Failure(string message)
    {
        if (IsAjaxRequest()) return BadRequest(new { success = false, message });

        TempData["CartError"] = message;
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjaxRequest() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}
