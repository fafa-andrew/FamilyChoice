using Application.Shared;
using Domain.Entities.Products;

namespace Application.Features.Orders;

public class OrderItemDto : BaseDto
{
    public int OrderId { get; set; }
    public int ProductVariantId { get; set; }
    public string ProductName { get; set; } = null!;
    public UnitOfMeasure Unit { get; set; }
    public long PackSize { get; set; }
    public int Quantity { get; set; }
    public long UnitPricePesewas { get; set; }
    public long TotalPesewas { get; set; }
}
