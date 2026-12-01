using Microsoft.AspNetCore.Http;

namespace Application.Abstractions.Identity.Auth;

public interface IUserContextSource
{
    bool CanResolve(HttpContext httpContext);
    UserContext Resolve(HttpContext httpContext);
    bool IsInRole(HttpContext httpContext, string role);
}