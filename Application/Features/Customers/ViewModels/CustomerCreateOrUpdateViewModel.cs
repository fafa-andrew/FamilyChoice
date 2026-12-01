using System.ComponentModel.DataAnnotations;
using Domain.Shared;

namespace Application.Features.Customers;

public sealed class CustomerCreateOrUpdateViewModel
{
    public int Id { get; init; }

    [Display(Name = "First name")]
    [Required(ErrorMessage = "First name is required")]
    [RegularExpression(Regexes.AlphaNumericPattern, ErrorMessage = "Enter a valid first name")]
    [MaxLength(100, ErrorMessage = "Max characters is 100")]
    public string FirstName { get; set; } = null!;

    [Display(Name = "Last name")]
    [Required(ErrorMessage = "Last name is required")]
    [RegularExpression(Regexes.AlphaNumericPattern, ErrorMessage = "Enter a valid last name")]
    [MaxLength(100, ErrorMessage = "Max characters is 100")]
    public string LastName { get; set; } = null!;

    [Display(Name = "Location")]
    [Required(ErrorMessage = "Location is required")]
    [RegularExpression(Regexes.AlphaNumericPattern, ErrorMessage = "Enter a valid location")]
    [MaxLength(500, ErrorMessage = "Max characters is 500")]
    public string Location { get; set; } = null!;

    [Display(Name = "Landmark")]
    [RegularExpression(Regexes.AlphaNumericPattern, ErrorMessage = "Enter a valid landmark")]
    [MaxLength(500, ErrorMessage = "Max characters is 500")]
    public string? Landmark { get; set; }
}
