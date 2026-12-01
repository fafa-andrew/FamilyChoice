using Domain.Entities.Orders;
using Mapster;

namespace Application.Features.Carts;

public class CartMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Cart, CartDto>();

        config.NewConfig<CartItem, CartItemDto>()
            .Map(dest => dest.ProductName, src => src.ProductVariant.Product.Name)
            .Map(dest => dest.Sku, src => src.ProductVariant.Sku)
            .Map(dest => dest.Unit, src => src.ProductVariant.Unit)
            .Map(dest => dest.PackSize, src => src.ProductVariant.PackSize)
            .Map(dest => dest.UnitPricePesewas, src => src.ProductVariant.PricePesewas)
            .Map(dest => dest.IsAvailable, src => src.ProductVariant.IsAvailable && src.ProductVariant.Product.IsActive);
    }
}
