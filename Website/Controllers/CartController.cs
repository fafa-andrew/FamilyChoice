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

    [HttpGet]
    public async Task<ActionResult> Stepper(int productVariantId, CancellationToken ct)
    {
        var cart = await cachedCartService.GetAsync(ct);
        var quantity = cart.QuantitiesByVariantId.GetValueOrDefault(productVariantId);
        var stepper = new CartStepper(productVariantId, quantity);
        return PartialView("_CartStepper", stepper);
    }

    [HttpPost]
    public Task<ActionResult> Add(CartItemViewModel model, CancellationToken ct)
    {
        return RunAsync(AddAsync);

        async Task<string> AddAsync()
        {
            var productName = await cachedCartService.AddItemAsync(model.ProductVariantId, model.Quantity, ct);
            return $"{productName} added.";
        }
    }

    [HttpPost]
    public Task<ActionResult> Decrease(int productVariantId, CancellationToken ct)
    {
        var action = () => cachedCartService.DecreaseItemAsync(productVariantId, ct);
        return RunAsync(action, "Basket updated.");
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

    private Task<ActionResult> RunAsync(Func<Task> action, string successMessage)
    {
        return RunAsync(RunWithMessageAsync);

        async Task<string> RunWithMessageAsync()
        {
            await action();
            return successMessage;
        }
    }

    private async Task<ActionResult> RunAsync(Func<Task<string>> action)
    {
        if (!ModelState.IsValid)
        {
            return Failure("Please check the quantities and notes, then try again.");
        }

        try
        {
            var successMessage = await action();
            return Success(successMessage);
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
