using Microsoft.AspNetCore.Identity;

namespace Application.Shared;

public class ApplicationUser : IdentityUser<int>
{
    public bool IsAdminLocked { get; set; }
    public string TimeZone { get; set; } = "UTC";
    public DateTime? PasswordResetDate { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public DateTime CreatedOn { get; set; }
}