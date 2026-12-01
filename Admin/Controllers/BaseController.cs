using System.Text;
using Application.Abstractions.Identity;
using Application.Abstractions.Identity.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Vereyon.Web;

namespace Admin.Controllers;

[Authorize(Roles = "root, sysadmin")]
public class BaseController(
    IFlashMessage flashMessage,
    IUserProvider userProvider)
    : Controller
{
    public UserContext UserContext = userProvider.CurrentUser;

    protected void FlashError(string msg)
    {
        flashMessage.Danger(msg);
    }

    protected void FlashWarning(string msg)
    {
        flashMessage.Warning(msg);
    }

    protected void FlashInfo(string msg)
    {
        flashMessage.Info(msg);
    }

    protected void FlashSuccess(string msg)
    {
        flashMessage.Confirmation(msg);
    }

    protected void FlashValidationError(ModelStateDictionary modelStateDictionary)
    {
        var errors = new List<string>();

        foreach (var modelState in modelStateDictionary.Values)
        {
            foreach (var modelError in modelState.Errors)
            {
                errors.Add(modelError.ErrorMessage);
            }
        }

        var sb = new StringBuilder();
        sb.AppendLine("These errors require your attention:");
        sb.AppendLine(string.Join(", ", errors));

        flashMessage.Warning(sb.ToString());
    }
}
