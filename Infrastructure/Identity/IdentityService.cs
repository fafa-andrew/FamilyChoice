using System.Security.Claims;
using System.Web;
using Application.Abstractions.Data;
using Application.Abstractions.Identity;
using Application.Shared;
using Domain.DI;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity;

[AutoRegister]
public sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager
    ) : IIdentityService
{
    public async Task<List<ApplicationUser>> GetAllUsersAsync()
    {
        return await userManager.Users.ToListAsync();
    }

    public async Task<bool> UserExists(int userId)
    {
        var user = await FindByIdAsync(userId);
        return user is not null;
    }

    public async Task<List<UserDto>> GetUsers(CancellationToken ct)
    {
       return await userManager.Users
           .Select(x=> GetUserDto(x))
           .ToListAsync(ct);
    }

    public async Task<IdentityResult> CreateUserAsync(CreateUserDto dto)
    {
        var accountExists = await AccountExists(dto.Email);
        if (accountExists) throw new InvalidOperationException("Account already exists. Please login.");
        
        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            IsAdminLocked = false,
            EmailConfirmed = false,
            CreatedOn = DateTime.UtcNow
        };
        
        var result = await userManager.CreateAsync(user, dto.Password);
        return result;
    }

    public async Task ConfirmUserAsync(UserDto dto)
    {
        var user = await userManager.FindByIdAsync(dto.Id.ToString());
        if(user is null) throw new RecordNotFoundException("User not found");
        
        user.EmailConfirmed = true;
        await userManager.UpdateAsync(user);
    }

    public async Task<UserDto?> FindByIdAsync(int userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        return user is null ? null : GetUserDto(user);
    }

    public async Task<UserDto?> FindByEmailAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        return user is null ? null : GetUserDto(user);
    }
    
    public async Task<(bool success, IEnumerable<IdentityError>? errors)> ChangeUsernameAsync(string email, string username)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null) throw new RecordNotFoundException("User not found");

        // Short-circuit if nothing changes
        if (string.Equals(user.Email, username, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(user.UserName, username, StringComparison.OrdinalIgnoreCase))
        {
            return (true, null);
        }

        // Change Email (requires token)
        var emailToken = await userManager.GenerateChangeEmailTokenAsync(user, username);
        var emailResult = await userManager.ChangeEmailAsync(user, username, emailToken);
        if (!emailResult.Succeeded)
        {
            return (false, emailResult.Errors);
        }

        // Keep UserName in sync with Email
        var userNameResult = await userManager.SetUserNameAsync(user, username);
        if (!userNameResult.Succeeded)
        {
            return (false, userNameResult.Errors);
        }

        return (true, null);
    }


    public async Task<bool> CheckPasswordAsync(int userId, string password)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        return user is not null && await userManager.CheckPasswordAsync(user, password);
    }

    public async Task<(bool, IEnumerable<IdentityError>?)> ResetPasswordAsync(
        string email, 
        string code, 
        string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null) return (false, null);

        code = HttpUtility.UrlDecode(code);
        var result = await userManager.ResetPasswordAsync(user, code, password);
        if (!result.Succeeded) return (false, result.Errors);
        
        user.PasswordResetDate = DateTime.UtcNow;
        await userManager.UpdateAsync(user);
        
        return (true, null);
    }

    public async Task<(bool success, IEnumerable<IdentityError>? errors)> ChangePasswordAsync(
        string email, 
        string oldPassword, 
        string newPassword)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null) throw new RecordNotFoundException("User not found");

        var result = await userManager.ChangePasswordAsync(user, oldPassword, newPassword);
        return result.Succeeded ? (true, null) : (false, result.Errors);
    }

    public async Task<PasswordTokenResponse> GetPasswordTokenAsync(string email)
    {
        var response = new PasswordTokenResponse {Code = null};
        var user = await userManager.FindByEmailAsync(email);
        if (user is not {EmailConfirmed: true}) return response;

        var code = await userManager.GeneratePasswordResetTokenAsync(user);
        response.Code = HttpUtility.UrlEncode(code);
        response.Email = email;
        response.UserId = user.Id;
        
        return response;
    }

    public async Task<bool> IsInRoleAsync(int userId, string role)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        return user is not null && await userManager.IsInRoleAsync(user, role);
    }

    public async Task AddToRoleAsync(int userId, string role)
    {
        var user = await userManager.FindByIdAsync(userId.ToString()) ?? 
                   throw new InvalidOperationException("User not found");
        
        var result = await userManager.AddToRoleAsync(user, role);
        
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(e => e.Description)));
    }

    public async Task<bool> SignInAsync(string email, string password, bool rememberMe)
    {
        var result = await signInManager.PasswordSignInAsync(email, password, rememberMe, false);
        if (!result.Succeeded) return false;
        
        var user = await userManager.FindByEmailAsync(email);
        user!.LastLoginDate = DateTime.UtcNow;
        await userManager.UpdateAsync(user);
        
        return true;
    }

    public async Task SignInAsync(string userId)
    {
        var originalUser = await userManager.FindByIdAsync(userId);
        await signInManager.SignInAsync(originalUser!, isPersistent: true);
    }

    public async Task SignOutAsync()
    {
        await signInManager.SignOutAsync();
    }

    public async Task UpdateUserTimeZoneAsync(int userId, string timeZone)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null) throw new RecordNotFoundException("User not found");

        var isKnownTimeZone = TimeZoneInfo.TryFindSystemTimeZoneById(timeZone, out _);
        if (!isKnownTimeZone) throw new ArgumentException($"Unknown time zone '{timeZone}'.", nameof(timeZone));

        user.TimeZone = timeZone;
        user.ModifiedOn = DateTime.UtcNow;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"The time zone couldn't be updated: {string.Join(" ", result.Errors.Select(x => x.Description))}");
    }

    public async Task<(ClaimsPrincipal claimsPrincipal, UserDto User)> GetClaimsPrincipalAsync(int userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null) throw new RecordNotFoundException("User not found");

        var userPrincipal = await signInManager.CreateUserPrincipalAsync(user);
        var userDto = GetUserDto(user);
        return (userPrincipal, userDto);
    }
    
    public async Task<IReadOnlyDictionary<int, UserDto>> FindByIdsAsync(IReadOnlyCollection<int> userIds, CancellationToken ct = default)
    {
        if (userIds.Count == 0) return new Dictionary<int, UserDto>();

        var users = await userManager.Users
            .AsNoTracking()
            .Where(x => userIds.Contains(x.Id))
            .Select(x => GetUserDto(x))
            .ToListAsync(ct);

        return users.ToDictionary(x => x.Id);
    }

    public async Task<bool> HasAnyRoleAsync(int userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        return user is not null && (await userManager.GetRolesAsync(user)).Count > 0;
    }

    public async Task DeleteUserAsync(int userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null) return;

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"The account couldn't be deleted: {string.Join(" ", result.Errors.Select(x => x.Description))}");
    }

    public async Task UpdateSecurityStampAsync(int userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null) return;

        var result = await userManager.UpdateSecurityStampAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"The user's sessions couldn't be ended: {string.Join(" ", result.Errors.Select(x => x.Description))}");
    }

    private static UserDto GetUserDto(ApplicationUser user)
    {
        return new UserDto(
            user.Id,
            user.Email!,
            user.PhoneNumber,
            user.EmailConfirmed,
            user.IsAdminLocked,
            user.PasswordResetDate,
            user.LastLoginDate,
            user.ModifiedOn,
            user.CreatedOn
        );
    }
    
    private async Task<bool> AccountExists(string email)
    {
        return await userManager.FindByEmailAsync(email) != null;
    }
}