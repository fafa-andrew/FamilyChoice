namespace Application.Abstractions.Identity;

public sealed record UserDto(
    int Id,
    string Email,
    string? PhoneNumber,
    bool EmailConfirmed,
    bool IsAdminLocked,
    DateTime? PasswordResetDate,
    DateTime? LastLoginDate,
    DateTime? ModifiedOn,
    DateTime CreatedOn
);