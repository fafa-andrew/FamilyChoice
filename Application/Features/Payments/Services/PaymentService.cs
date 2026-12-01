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
    Task<PaymentSummary> GetSummaryAsync(CancellationToken ct = default);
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
    
    public async Task<PaymentSummary> GetSummaryAsync(CancellationToken ct = default)
    {
        var payments = _paymentRepository.All();
        var totals = await payments
            .GroupBy(x => x.Status)
            .Select(g => new { Status = g.Key, Count = g.Count(), Amount = g.Sum(x => x.AmountPesewas) })
            .ToListAsync(ct);

        var succeeded = totals.SingleOrDefault(x => x.Status == PaymentStatus.Succeeded);
        var refunded = totals.SingleOrDefault(x => x.Status == PaymentStatus.Refunded);

        return new PaymentSummary(
            succeeded?.Count ?? 0,
            succeeded?.Amount ?? 0,
            refunded?.Count ?? 0,
            refunded?.Amount ?? 0);
    }
}
