using System.ComponentModel.DataAnnotations;

namespace Application.Features.Products;

public sealed class ProductVariantPriceViewModel
{
    [Required]
    public string Sku { get; set; } = null!;

    [Display(Name = "Price (GHS)")]
    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Price must be between GHS 0.01 and GHS 1,000,000")]
    public decimal Price { get; set; }
}
