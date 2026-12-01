using Application.Shared;
using Domain.Entities.Products;

namespace Application.Features.Products;

public class ProductVariantDto : BaseDto
{
    public int ProductId { get; set; }
    public string Sku { get; set; } = null!;
    public UnitOfMeasure Unit { get; set; }
    public long PackSize { get; set; }
    public long PricePesewas { get; set; }
    public bool IsAvailable { get; set; }
}
