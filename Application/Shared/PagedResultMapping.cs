using Mapster;

namespace Application.Shared;

public sealed class PagedResultMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig(typeof(PagedResultDto<>), typeof(PagedResultDto<>))
            .Map("Items", "Items")
            .Map("TotalCount", "TotalCount")
            .Map("Page", "Page")
            .Map("Size", "Size");
    }
}