using Application.Shared;
using Domain.Entities.Products;

namespace Application.Features.Products;

public class ProductDto : BaseDto
{
    public string Name { get; set; } = null!;
    public string? LocalName { get; set; }
    public Category Category { get; set; }
    public bool IsActive { get; set; }
    public List<ProductVariantDto> Variants { get; set; } = [];
    public long? LowestPricePesewas => Variants.Count == 0 ? null : Variants.Min(x => x.PricePesewas);
    public long? HighestPricePesewas => Variants.Count == 0 ? null : Variants.Max(x => x.PricePesewas);
}
