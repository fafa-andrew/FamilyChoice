using Application.Abstractions.Data;
using Application.Abstractions.Data.Repositories;
using Domain.DI;
using Domain.Entities.Orders;
using Domain.Entities.Payments;
using MapsterMapper;

namespace Application.Features.Orders;

public interface IOrderService : IGetAndDeleteService<Order, OrderDto>
{
    Task<OrderDto> GetWithItemsAsync(int id, CancellationToken ct = default);
    Task<OrderDetails> GetDetailsAsync(int id, CancellationToken ct = default);
    Task ChangeStatusAsync(int id, OrderStatusTrigger trigger, CancellationToken ct = default);
}

[AutoRegister]
public sealed class OrderService(
    IBaseRepository<Order> orderRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : GetAndDeleteService<Order, OrderDto>(orderRepository, unitOfWork, mapper), IOrderService
{
    private readonly IBaseRepository<Order> _orderRepository = orderRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;

    public async Task<OrderDto> GetWithItemsAsync(int id, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetAsync(id, false, q => q.IncludeItems(), ct);
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDetails> GetDetailsAsync(int id, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetAsync(id, false, q => q.IncludeDetails(), ct);

        var stateMachine = new OrderStateMachine(order);
        var permittedTriggers = stateMachine.PermittedTriggers;
        var staffTriggers = permittedTriggers
            .Where(x => x != OrderStatusTrigger.Refund)
            .OrderBy(x => x)
            .ToList();
       
        var canRefund = permittedTriggers.Contains(OrderStatusTrigger.Refund);
        var refundablePaymentIds = canRefund
            ? order.Payments.Where(x => x.Status == PaymentStatus.Succeeded).Select(x => x.Id).ToHashSet()
            : [];

        var orderDto = _mapper.Map<OrderDto>(order);
        return new OrderDetails(orderDto, staffTriggers, refundablePaymentIds);
    }

    public async Task ChangeStatusAsync(int id, OrderStatusTrigger trigger, CancellationToken ct = default)
    {
        if (trigger is OrderStatusTrigger.Refund)
            throw new InvalidOperationException($"{trigger} is set by the payment process and can't be applied by staff.");

        var order = await _orderRepository.GetAsync(id, true, ct: ct);

        var stateMachine = new OrderStateMachine(order);
        stateMachine.Fire(trigger);

        await _unitOfWork.SaveChangesAsync(ct);
    }
}
