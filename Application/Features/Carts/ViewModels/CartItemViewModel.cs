using System.ComponentModel.DataAnnotations;

namespace Application.Features.Carts;

public sealed class CartItemViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a product")]
    public int ProductVariantId { get; set; }

    [Display(Name = "Quantity")]
    [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000")]
    public int Quantity { get; set; } = 1;
}
