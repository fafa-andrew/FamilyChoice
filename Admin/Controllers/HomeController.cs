using Application.Abstractions.Identity.Auth;
using Microsoft.AspNetCore.Mvc;
using Vereyon.Web;

namespace Admin.Controllers;

public class HomeController(
    IFlashMessage flashMessage,
    IUserProvider userProvider)
    : BaseController(flashMessage, userProvider)
{
    public ActionResult Index()
    {
        return View();
    }
}
