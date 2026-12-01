namespace Application.Abstractions.Identity;

public class PhoneVerification
{
    public string Phone { get; set; } = null!;
    public string Code { get; set; } = null!;
}