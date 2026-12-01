namespace Application.Abstractions.Identity;

public class PasswordTokenResponse
{
    public int UserId { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Code { get; set; }
}