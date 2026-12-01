using Domain.Entities.Orders;
using Mapster;

namespace Application.Features.Orders;

public class OrderMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Order, OrderDto>();
        config.NewConfig<OrderItem, OrderItemDto>();
    }
}
