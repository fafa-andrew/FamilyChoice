using Microsoft.Extensions.Options;
using System.Security.Claims;
using Application.Abstractions.Data.Repositories;
using Application.Shared;
using Infrastructure.Identity.Auth;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity;

public sealed class AppClaimsPrincipalFactory(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<int>> roleManager,
    IOptions<IdentityOptions> optionsAccessor,
    ICustomerRepository customerRepository)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole<int>>(userManager, roleManager, optionsAccessor)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        var customer = await customerRepository.GetByUserIdAsync(user.Id);
        if (customer is null) return identity;
        identity.AddClaim(new Claim(CustomClaimTypes.ActiveCustomerId, customer.Id.ToString()));

        return identity;
    }
}