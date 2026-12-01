using Application.Abstractions.Identity;
using Application.Abstractions.Identity.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models;
using Vereyon.Web;

namespace Admin.Controllers;

public class AccountController(
    IIdentityService identityService,
    IUserProvider userProvider,
    IFlashMessage flashMessage)
    : BaseController(flashMessage, userProvider)
{

    [AllowAnonymous]
    public ActionResult AccessDenied(string returnUrl)
    {
        FlashError("Access denied.");
        return RedirectToAction("Login", new {returnUrl});
    }

    [AllowAnonymous]
    public ActionResult Login(string returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<ActionResult> Login(LoginViewModel model, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            FlashValidationError(ModelState);
            return View(model);
        }

        var success = await identityService.SignInAsync(model.Email, model.Password, model.RememberMe);
        if (success)
        {
            if (string.IsNullOrEmpty(returnUrl)) return RedirectToAction("Index", "Home");
            return LocalRedirect(returnUrl);
        }

        FlashError("Invalid login attempt.");
        return View(model);
    }

    public async Task<ActionResult> LogOff()
    {
        await identityService.SignOutAsync();
        return RedirectToAction("login");
    }
}
