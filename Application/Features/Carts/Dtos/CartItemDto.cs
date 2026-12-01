using Application.Shared;
using Domain.Entities.Products;

namespace Application.Features.Carts;

public class CartItemDto : BaseDto
{
    public int CartId { get; set; }
    public int ProductVariantId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public UnitOfMeasure Unit { get; set; }
    public long PackSize { get; set; }
    public long UnitPricePesewas { get; set; }
    public bool IsAvailable { get; set; }
    public int Quantity { get; set; }
    public long TotalPesewas => Quantity * UnitPricePesewas;
}
