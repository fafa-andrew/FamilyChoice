using System.ComponentModel.DataAnnotations;
using Domain.Shared;

namespace Application.Features.Carts;

public sealed class CartNotesViewModel
{
    [Display(Name = "Notes")]
    [RegularExpression(Regexes.AlphaNumericPattern, ErrorMessage = "Enter valid notes")]
    [MaxLength(2000, ErrorMessage = "Max characters is 2000")]
    public string? Notes { get; set; }
}
