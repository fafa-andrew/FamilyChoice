using Application.Shared;
using Domain.Entities.Products;
using Mapster;

namespace Application.Features.Products;

public class ProductMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Product, ProductDto>();
        config.NewConfig<ProductVariant, ProductVariantDto>();
        config.NewConfig<ProductCreateOrUpdateViewModel, ProductDto>().TwoWays();
        config.NewConfig<ProductVariantCreateViewModel, ProductVariantDto>()
            .Map(dest => dest.PricePesewas, src => MoneyConverter.ToPesewas(src.Price));
        config.NewConfig<ProductVariantDto, ProductVariantCreateViewModel>()
            .Map(dest => dest.Price, src => MoneyConverter.ToCedis(src.PricePesewas));
    }
}
