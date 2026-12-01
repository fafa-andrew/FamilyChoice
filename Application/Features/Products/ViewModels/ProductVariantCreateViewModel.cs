using System.ComponentModel.DataAnnotations;
using Domain.Entities.Products;
using Domain.Shared;

namespace Application.Features.Products;

public sealed class ProductVariantCreateViewModel
{
    public int ProductId { get; set; }

    [Display(Name = "SKU")]
    [Required(ErrorMessage = "SKU is required")]
    [RegularExpression("^[A-Za-z0-9]+(?:-[A-Za-z0-9]+)*$", ErrorMessage = "Use letters, numbers and single hyphens")]
    [MaxLength(50, ErrorMessage = "Max characters is 50")]
    public string Sku { get; set; } = null!;

    [Display(Name = "Unit")]
    [Required(ErrorMessage = "Unit is required")]
    [EnumDataType(typeof(UnitOfMeasure), ErrorMessage = "Choose a valid unit")]
    public UnitOfMeasure Unit { get; set; }

    [Display(Name = "Pack size")]
    [Range(1, long.MaxValue, ErrorMessage = "Pack size must be at least 1")]
    public long PackSize { get; set; } = 1;

    [Display(Name = "Price (GHS)")]
    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Price must be between GHS 0.01 and GHS 1,000,000")]
    public decimal Price { get; set; }
}
