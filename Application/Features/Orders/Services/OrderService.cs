using Application.Abstractions.Data;
using Application.Abstractions.Data.Repositories;
using Domain.DI;
using Domain.Entities.Orders;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Orders;

public interface IOrderService : IGetAndDeleteService<Order, OrderDto>
{
    Task<OrderDto> GetWithItemsAsync(int id, CancellationToken ct = default);
    Task<OrderDetails> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyDictionary<OrderStatus, int>> CountByStatusAsync(CancellationToken ct = default);
    Task<OrderDto> GetForCustomerAsync(int id, int customerId, CancellationToken ct = default);
    Task<IReadOnlyList<OrderDto>> ListForCustomerAsync(int customerId, CancellationToken ct = default);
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
        var order = await _orderRepository.GetAsync(id, false, q => q.Include(x => x.Items), ct);
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDetails> GetDetailsAsync(int id, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetAsync(id, false, q => q
            .Include(x => x.Customer)
            .Include(x => x.Items)
            .Include(x => x.Payments), ct);

        var stateMachine = new OrderStateMachine(order);
        var permittedTriggers = stateMachine.PermittedTriggers;
        var staffTriggers = permittedTriggers
            .Where(x => x != OrderStatusTrigger.Refund)
            .OrderBy(x => x)
            .ToList();
        var canRefund = permittedTriggers.Contains(OrderStatusTrigger.Refund);

        var orderDto = _mapper.Map<OrderDto>(order);
        return new OrderDetails(orderDto, staffTriggers, canRefund);
    }

    public async Task<IReadOnlyDictionary<OrderStatus, int>> CountByStatusAsync(CancellationToken ct = default)
    {
        var orders = _orderRepository.All();
        var counts = await orders
            .GroupBy(x => x.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        return counts.ToDictionary(x => x.Status, x => x.Count);
    }

    public async Task<OrderDto> GetForCustomerAsync(int id, int customerId, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetAsync(id, false, q => q.Include(x => x.Items), ct);
        if (order.CustomerId != customerId) throw new RecordNotFoundException($"Order with Id={id} not found");

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<IReadOnlyList<OrderDto>> ListForCustomerAsync(int customerId, CancellationToken ct = default)
    {
        var orders = await _orderRepository
            .All(q => q
                .Where(x => x.CustomerId == customerId)
                .OrderByDescending(x => x.CreatedOn))
            .ToListAsync(ct);

        return _mapper.Map<List<OrderDto>>(orders);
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
