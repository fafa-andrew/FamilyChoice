using Application.Shared;

namespace Application.Features.Customers;

public class CustomerDto : BaseDto
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Location { get; set; } = null!;
    public string? Landmark { get; set; }
    public string FullName => $"{FirstName} {LastName}";
}
