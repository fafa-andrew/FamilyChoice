using Application.Abstractions.Data;
using Application.Abstractions.Data.Repositories;
using Domain.DI;
using Domain.Entities.Orders;
using Domain.Entities.Payments;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Payments;

public interface IPaymentService : IGetAndDeleteService<Payment, PaymentDto>
{
    Task MarkRefundedAsync(int id, CancellationToken ct = default);
    Task<PaymentDto> GetForCustomerAsync(int id, int customerId, CancellationToken ct = default);
    Task<IReadOnlyList<PaymentDto>> ListForOrderAsync(int orderId, CancellationToken ct = default);
}

[AutoRegister]
public sealed class PaymentService(
    IBaseRepository<Payment> paymentRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : GetAndDeleteService<Payment, PaymentDto>(paymentRepository, unitOfWork, mapper), IPaymentService
{
    private readonly IBaseRepository<Payment> _paymentRepository = paymentRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;

    public async Task MarkRefundedAsync(int id, CancellationToken ct = default)
    {
        var payment = await _paymentRepository.GetAsync(id, true, q => q.Include(x => x.Order), ct);
        payment.MarkRefunded();

        var orderStateMachine = new OrderStateMachine(payment.Order);
        orderStateMachine.Fire(OrderStatusTrigger.Refund);

        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<PaymentDto> GetForCustomerAsync(int id, int customerId, CancellationToken ct = default)
    {
        var payment = await _paymentRepository.GetAsync(id, ct: ct);
        if (payment.CustomerId != customerId) throw new RecordNotFoundException($"Payment with Id={id} not found");

        return _mapper.Map<PaymentDto>(payment);
    }

    public async Task<IReadOnlyList<PaymentDto>> ListForOrderAsync(int orderId, CancellationToken ct = default)
    {
        var payments = await _paymentRepository
            .All(q => q
                .Where(x => x.OrderId == orderId)
                .OrderByDescending(x => x.CreatedOn))
            .ToListAsync(ct);

        return _mapper.Map<List<PaymentDto>>(payments);
    }
}
