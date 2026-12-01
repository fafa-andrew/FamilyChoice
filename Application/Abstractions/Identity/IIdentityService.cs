using System.Security.Claims;
using Application.Shared;
using Microsoft.AspNetCore.Identity;

namespace Application.Abstractions.Identity;

public interface IIdentityService
{
    Task<List<ApplicationUser>> GetAllUsersAsync();
    Task<bool> UserExists(int id);
    Task<List<UserDto>> GetUsers(CancellationToken ct);
    Task<IdentityResult> CreateUserAsync(CreateUserDto dto);
    Task ConfirmUserAsync(UserDto dto);
    Task<UserDto?> FindByIdAsync(int userId);
    Task<UserDto?> FindByEmailAsync(string email);
    Task<bool> CheckPasswordAsync(int userId, string password);
    
    Task<(bool success, IEnumerable<IdentityError>? errors)> ResetPasswordAsync(
        string email,
        string code,
        string password);
    Task<(bool success, IEnumerable<IdentityError>? errors)> ChangePasswordAsync(
        string email, 
        string code,
        string password);
    
    Task<(bool success, IEnumerable<IdentityError>? errors)> ChangeUsernameAsync(string email, string username);
    
    Task<PasswordTokenResponse> GetPasswordTokenAsync(string email);
    Task<bool> IsInRoleAsync(int userId, string role);
    Task AddToRoleAsync(int userId, string role);
    Task<bool> SignInAsync(string email, string password, bool rememberMe);
    Task SignInAsync(string userId);
    Task SignOutAsync();
    Task UpdateUserTimeZoneAsync(int userId, string timeZone);
    Task<(ClaimsPrincipal claimsPrincipal, UserDto User)> GetClaimsPrincipalAsync(int userId);
}