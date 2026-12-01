using System.ComponentModel.DataAnnotations;
using Domain.Entities.Products;
using Domain.Shared;

namespace Application.Features.Products;

public sealed class ProductCreateOrUpdateViewModel
{
    public int Id { get; init; }

    [Display(Name = "Name")]
    [Required(ErrorMessage = "Name is required")]
    [RegularExpression(Regexes.AlphaNumericPattern, ErrorMessage = "Enter a valid name")]
    [MaxLength(250, ErrorMessage = "Max characters is 250")]
    public string Name { get; set; } = null!;

    [Display(Name = "Local name")]
    [RegularExpression(Regexes.AlphaNumericPattern, ErrorMessage = "Enter a valid local name")]
    [MaxLength(250, ErrorMessage = "Max characters is 250")]
    public string? LocalName { get; set; }

    [Display(Name = "Category")]
    [Required(ErrorMessage = "Category is required")]
    [EnumDataType(typeof(Category), ErrorMessage = "Choose a valid category")]
    public Category Category { get; set; }
}
