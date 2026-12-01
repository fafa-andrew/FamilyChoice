using Application.Abstractions.Identity;
using Application.Abstractions.Identity.Auth;
using Domain.DI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Infrastructure.Identity.Auth;

[AutoRegister]
public sealed class HeaderUserContextSource : IUserContextSource
{
    public bool CanResolve(HttpContext httpContext)
        => httpContext.User.Identity?.IsAuthenticated == true && IsApiRequest(httpContext);

    private static bool IsApiRequest(HttpContext httpContext)
    {
        var endpoint = httpContext.GetEndpoint();
        return endpoint?.Metadata.GetMetadata<ApiControllerAttribute>() is not null;
    }

    public UserContext Resolve(HttpContext httpContext)
    {
        var user = httpContext.User;

        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? throw new InvalidOperationException("Authenticated user id claim is missing.");
        
        _ = int.TryParse(userIdClaim, out var userId);
        _ = int.TryParse(user.FindFirstValue(CustomClaimTypes.ActiveCustomerId), out var accountId);

        var isRootAdmin = user.IsInRole("root") || user.IsInRole("sysadmin");

        return new UserContext(userId, isRootAdmin, false);
    }

    public bool IsInRole(HttpContext httpContext, string role)
        => httpContext.User.IsInRole(role);
}