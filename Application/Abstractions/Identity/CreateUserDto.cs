namespace Application.Abstractions.Identity;

public sealed record CreateUserDto(
    string Email,
    string Password,
    string BusinessName
);