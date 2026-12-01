using Domain.Entities.Orders;

namespace Application.Features.Orders;

public sealed record OrderDetails(
    OrderDto Order,
    IReadOnlyList<OrderStatusTrigger> StaffTriggers,
    IReadOnlySet<int> RefundablePaymentIds);
