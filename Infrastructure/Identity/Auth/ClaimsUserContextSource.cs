using System.Security.Claims;
using Application.Abstractions.Identity;
using Application.Abstractions.Identity.Auth;
using Domain.DI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Infrastructure.Identity.Auth;

[AutoRegister]
public sealed class ClaimsUserContextSource : IUserContextSource
{
    private static readonly string[] SourceArray = ["root", "sysadmin"];

    public bool CanResolve(HttpContext httpContext) 
        => httpContext.User.Identity?.IsAuthenticated == true
        && !IsApiRequest(httpContext);

    private static bool IsApiRequest(HttpContext httpContext)
    {
        var endpoint = httpContext.GetEndpoint();
        return endpoint?.Metadata.GetMetadata<ApiControllerAttribute>() is not null;
    }
    
    public UserContext Resolve(HttpContext httpContext)
    {
        var user = httpContext.User;
        var isRootAdmin = SourceArray.Any(user.IsInRole);

        _ = int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var userId);
        _ = int.TryParse(user.FindFirstValue(CustomClaimTypes.ActiveCustomerId), out var accountId);

        return new UserContext(userId, isRootAdmin, false);
    }

    public bool IsInRole(HttpContext httpContext, string role) => httpContext.User.IsInRole(role);
}