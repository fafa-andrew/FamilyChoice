using Domain.Entities.Orders;

namespace Application.Features.Orders;

public sealed record OrderDetails(
    OrderDto Order,
    IReadOnlyList<OrderStatusTrigger> StaffTriggers,
    bool CanRefund);
