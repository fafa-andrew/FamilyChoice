using Application.Shared;

namespace Application.Features.Carts;

public class CartDto : OwnedBaseDto
{
    public string? Notes { get; set; }
    public List<CartItemDto> Items { get; set; } = [];
    public long SubtotalPesewas => Items.Sum(x => x.TotalPesewas);
}
