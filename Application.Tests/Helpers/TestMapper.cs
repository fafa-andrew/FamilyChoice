using Application.Features.Customers;
using Mapster;
using MapsterMapper;

namespace Application.Tests.Helpers;

public static class TestMapper
{
    public static IMapper Create()
    {
        var config = new TypeAdapterConfig();
        config.Scan(typeof(CustomerMapper).Assembly);
        config.Default.MapToConstructor(true);

        return new Mapper(config);
    }
}
