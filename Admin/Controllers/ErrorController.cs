using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Admin.Controllers;

[AllowAnonymous]
public class ErrorController : Controller
{
    public ActionResult AppError()
    {
        return View();
    }

    public ActionResult PageNotFound()
    {
        return View();
    }
}
