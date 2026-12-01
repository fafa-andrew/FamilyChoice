using Application.Abstractions.Identity;
using Application.Abstractions.Identity.Auth;
using Domain.DI;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Identity.Auth;

[AutoRegister]
public sealed class CompositeUserProvider(IHttpContextAccessor http, IEnumerable<IUserContextSource> sources) : IUserProvider
{
    private readonly IReadOnlyList<IUserContextSource> _sources = sources.ToList();

    public UserContext CurrentUser
    {
        get
        {
            var ctx = http.HttpContext;
            if (ctx == null)
            {
                //This is mainly to allow background jobs for now. Fix it later so unauthenticated requests
                //don't masquerade as background jobs.
                return new UserContext(0, false, true);
            }

            var source = _sources.FirstOrDefault(s => s.CanResolve(ctx));
            return source?.Resolve(ctx) ?? new UserContext(0, false, false);
        }
    }
}